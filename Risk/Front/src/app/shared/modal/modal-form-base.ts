import {
  Directive,
  OnInit,
  AfterViewInit,
  OnDestroy,
  inject,
  signal,
  computed,
  effect,
  output,
  viewChild,
  input,
  DestroyRef,
  ChangeDetectionStrategy
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable, catchError, of, finalize } from 'rxjs';

import { ModalComponent } from './modal';
import { ModalConfig } from './modal.config';
import { BreadcrumbService } from '../../services/framework-services/breadcrumb.service';
import { ServiceBase } from '../../services/framework-services/service.base';
import { ToastService } from '../../services/framework-services/toast.service';

import Swal from 'sweetalert2';
import {EMPTY} from 'rxjs';

interface PermissionSearchModel {
  permissionTitle: string;
  userClassificationLevelGuid: string;
}

@Directive()
export class ModalFormBaseComponent<T extends ServiceBase, TModel> implements OnInit, AfterViewInit, OnDestroy {
  // Input signals
  public title = input<string>('');
  public permissionTitle = input<string>('');

  // State signals
  public form = signal<FormGroup | null>(null);
  public isModalShow = signal<boolean>(false);
  public records = signal<TModel[]>([]);
  readonly selections = signal<{guid:string;title:string;id:number}[]>([]);
  readonly selection = signal('');
  readonly selectedRows = computed(() => this.records().filter(row =>
    !this.selection() || (row as {guid:string}).guid === this.selection()));
  readonly selecting = signal(false);
  loadSelection() {
    if (this.selecting() || this.selections().length) return;
    this.selecting.set(true);
    this.service.getForCombo<{guid:string;title:string;id:number}[]>()
      .pipe(takeUntilDestroyed(this.destroyRef),finalize(()=>this.selecting.set(false)))
      .subscribe({next:values=>this.selections.set(values),error:()=>this.toastService.error('دریافت فهرست انتخاب ناموفق بود.')});
  }
  public isLoading = signal<boolean>(false);
  public modalConfig = signal<ModalConfig>(new ModalConfig());

  // Computed signals
  public hasRecords = computed(() => this.records().length > 0);
  public isFormValid = computed(() => this.form()?.valid ?? false);
  public isFormDirty = computed(() => this.form()?.dirty ?? false);

  // Output events using modern output()
  public afterListFetch = output<void>();
  public afterModalOpened = output<void>();
  public afterModalClose = output<void>();
  public afterEntityFetch = output<any>();
  public afterFormSubmit = output<number>();
  public afterDelete = output<void>();
  public afterReset = output<void>();

  // ViewChild using modern viewChild()
  private opsModalComponent = viewChild<ModalComponent>('opsModal');

  // Injected services
  protected readonly toastService = inject(ToastService);
  protected readonly destroyRef = inject(DestroyRef);
  private readonly router = inject(Router);
  private readonly breadcrumbService = inject(BreadcrumbService);

  // Service injection - to be provided by child components
  protected service!: T;

  constructor() {

    this.setupEffects();
  }

  private setupEffects(): void {
    // Effect to set breadcrumb when title changes
    effect(() => {
      const currentTitle = this.title();
      if (currentTitle) {
        this.breadcrumbService.setItems([{ label: currentTitle, routerLink: '' }]);
      }
    });

  }

  ngOnInit(): void { this.getList(); }

  ngAfterViewInit(): void {
    // Setup complete
  }

  ngOnDestroy(): void {
    // Cleanup is handled by takeUntilDestroyed
  }

  protected getList(): void {
    if (!this.service) {
      console.error('Service not provided to ModalFormBaseComponent');
      return;
    }

    this.isLoading.set(true);
    this.records.set([]);

    this.service.getList<TModel[]>()
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        catchError(error => {
          console.error('Error loading list:', error);
          this.toastService.error('خطا در بارگذاری لیست');
          return of([]);
        }),
        finalize(() => this.isLoading.set(false))
      )
      .subscribe(data => this.handleListSubscription(data));
  }

  private handleListSubscription(data: TModel[]): void {
    this.records.set(data);
    this.selections.set([]);
    this.selection.set("");
    this.afterListFetch.emit();
  }

  public async delete(id: any): Promise<void> {
    try {
      const result = await Swal.fire({title:'آیا از حذف این رکورد مطمئن هستید؟',icon:'warning',showCancelButton:true,confirmButtonText:'حذف',cancelButtonText:'انصراف'});
      if (!this.destroyRef.destroyed && result.value === true) {
        this.deleteRecord(id);
      }
    } catch (error) {
      console.error('Error in delete confirmation:', error);
    }
  }

  private deleteRecord(id: string | number): void {
    if (!this.service) return;

    this.service.delete(id)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        catchError(error => {
          console.error('Error deleting record:', error);
          this.toastService.error('خطا در حذف رکورد');
          return EMPTY;
        })
      )
      .subscribe(() => {
        this.getList();
        this.afterDelete.emit();
      });
  }

  public openOpsModal(guid: any = null): void {
    const modal = this.opsModalComponent();
    if (!modal) return;

    if (guid) {
      this.loadEntityForEdit(guid, modal);
    } else {
      this.resetFormForNew(modal);
    }
  }

  private loadEntityForEdit(guid: any, modal: ModalComponent): void {
    if (!this.service) return;

    this.service.getForEdit(guid)
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        catchError(error => {
          console.error('Error loading entity for edit:', error);
          this.toastService.error('خطا در بارگذاری اطلاعات');
          return EMPTY;
        })
      )
      .subscribe(data => {
        if (data) {
          const currentForm = this.form();
          if (currentForm) {
            currentForm.patchValue(data as { [key: string]: any });
          }
          this.afterEntityFetch.emit(data);
          this.afterModalOpened.emit();
          this.isModalShow.set(true);
          modal.open();
        }
      });
  }

  private resetFormForNew(modal: ModalComponent): void {
    const currentForm = this.form();
    if (currentForm) {
      currentForm.reset();
    }
    this.afterReset.emit();
    this.afterModalOpened.emit();
    this.isModalShow.set(true);
    modal.open();
  }

  readonly saving=signal(false);
  public submit(action:string):void {
    if(this.saving())return;
    if (!this.form()?.valid) {this.form()?.markAllAsTouched();return;}
    this.submitWithJson(action);
  }

  private submitWithJson(action: string): void {
    const currentForm = this.form();
    if (!currentForm || !this.service) return;

    const command = currentForm.value;
    const operation$ = command.guid
      ? this.service.edit(command)
      : this.service.create(command);

    this.saving.set(true);
    operation$.pipe(finalize(()=>this.saving.set(false)))
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        catchError(error => {
          console.error('Error submitting form:', error);
          if(error.status !== 200) this.toastService.error(error.message || "خطا در ثبت اطلاعات");
          return EMPTY;
        })
      )
      .subscribe(() => {
        this.handleCreateEditOps(action);
      });
  }

  private handleCreateEditOps(action: string): void {
    const currentForm = this.form();

    if (action === "new") {
      currentForm?.reset();
      // Remove jQuery dependency - handle select reset differently
      this.afterReset.emit();
    } else if (action === "exit") {
      const modal = this.opsModalComponent();
      modal?.close();
    }

    this.afterFormSubmit.emit(1);
    this.getList();
  }

  private resetSelectElements(): void {
    // Modern way to reset select elements without jQuery
    const selectElements = document.querySelectorAll<HTMLSelectElement>('#submitForm select');
    selectElements.forEach(select => {
      select.value = '';
      select.dispatchEvent(new Event('change'));
    });
  }

  public modalClosed(): void {
    const currentForm = this.form();
    if (currentForm) {
      currentForm.enable();
      currentForm.reset();
    }

    // Remove jQuery dependencies
    this.removeValidationClasses();
    this.removeActiveAttributes();

    this.isModalShow.set(false);
    this.afterModalClose.emit();
  }

  private removeValidationClasses(): void {
    const submitForm = document.getElementById('submitForm');
    submitForm?.classList.remove('was-validated');
  }

  private removeActiveAttributes(): void {
    const radioItems = document.querySelectorAll('.radioItem');
    radioItems.forEach(item => {
      item.removeAttribute('active');
    });
  }

  public navigateToExcelImportPage(id: any): void {
    this.router.navigate(['import-excel', id]);
  }

  // Helper method to refresh list
  public refreshList(): void {
    this.getList();
  }

  // Helper method to check if modal is open
  public isModalOpen(): boolean {
    return this.isModalShow();
  }
}
