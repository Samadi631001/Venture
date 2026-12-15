import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { ControlDetail } from '../../../core/models/ControlDetail';
import { ControlDetailService } from '../../../services/control-detail.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-control-detail',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './control-detail.html',
  styleUrls: ['./control-detail.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ControlDetailComponent extends RiskPage<ControlDetailService, ControlDetail> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ControlDetailService), 'ControlDetail', [
      { key: 'controlHeaderId', label: 'برنامه‌های کنترل', kind: 'choice', source: 'ControlHeader' },
      { key: 'startDate', label: 'تاریخ شروع', kind: 'date' },
      { key: 'endDate', label: 'تاریخ پایان', kind: 'date' },
      { key: 'projectDetailId', label: 'شناسه جزئیات پروژه', kind: 'number' },
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'resources', label: 'منابع', kind: 'text' },
      { key: 'executorPositionGuid', label: 'سمت مجری', kind: 'position' },
    ]);
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    const config = this.modalConfig();
    config.size = 'large';
    config.modalTitle = this.info.title;
    config.submitButtonLabel = 'ذخیره';
    config.dualSave = true;
    this.modalConfig.set(config);
  }

  private initializeForm(): void {
    const formGroup = this.fb.group({
      guid: [''],
      revision: [0],
      controlHeaderId: [null, [Validators.required, Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      startDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      endDate: [null, [Validators.maxLength(10), Validators.pattern(/^\d{4}\/(0[1-9]|1[0-2])\/(0[1-9]|[12]\d|3[01])$/)]],
      projectDetailId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      description: [null, [Validators.required, Validators.maxLength(300)]],
      resources: [null, [Validators.maxLength(1000)]],
      executorPositionGuid: [null],
    });
    this.form.set(formGroup);
  }
}
