import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { VentureMerge } from '../../../core/models/VentureMerge';
import { VentureMergeService } from '../../../services/venture-merge.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-venture-merge',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule],
  templateUrl: './venture-merge.html',
  styleUrls: ['./venture-merge.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureMergeComponent extends RiskPage<VentureMergeService, VentureMerge> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(VentureMergeService), 'VentureMerge', [
      { key: 'ventureId', label: 'ریسک‌های سازمانی', kind: 'choice', source: 'Venture' },
      { key: 'relatedId', label: 'شناسه مرتبط', kind: 'choice', source: 'Venture' },
      { key: 'creationDate', label: 'تاریخ ایجاد', kind: 'date' },
      { key: 'lastProcessStepId', label: 'آخرین مرحله فرایند', kind: 'choice', source: 'ProcessStep' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'medium';
    config.modalTitle = this.info.title;
    config.submitButtonLabel = 'ذخیره';
    config.dualSave = true;
    this.modalConfig.set(config);
  }

  private initializeForm(): void {
    const formGroup = this.fb.group({
      guid: [''],
      revision: [0],
      ventureId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      relatedId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      creationDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      lastProcessStepId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
