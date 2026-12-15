import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { EnvironmentalParameter } from '../../../core/models/EnvironmentalParameter';
import { EnvironmentalParameterService } from '../../../services/environmental-parameter.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-environmental-parameter',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './environmental-parameter.html',
  styleUrls: ['./environmental-parameter.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class EnvironmentalParameterComponent extends RiskPage<EnvironmentalParameterService, EnvironmentalParameter> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(EnvironmentalParameterService), 'EnvironmentalParameter', [
      { key: 'parent', label: 'والد', kind: 'number' },
      { key: 'levelNo', label: 'شماره سطح', kind: 'number' },
      { key: 'code', label: 'کد', kind: 'number' },
      { key: 'isLastLevel', label: 'آخرین سطح', kind: 'boolean' },
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'score', label: 'امتیاز', kind: 'decimal' },
      { key: 'totalCode', label: 'کد کامل', kind: 'text' },
      { key: 'pollutantTitle', label: 'عنوان آلاینده', kind: 'text' },
      { key: 'measuringUnit', label: 'واحد سنجش', kind: 'text' },
      { key: 'acceptableLimit', label: 'حد مجاز', kind: 'text' },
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
      parent: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      levelNo: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      code: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      isLastLevel: [null],
      title: [null, [Validators.maxLength(100)]],
      score: [null],
      totalCode: [null, [Validators.maxLength(50)]],
      pollutantTitle: [null, [Validators.maxLength(200)]],
      measuringUnit: [null, [Validators.maxLength(25)]],
      acceptableLimit: [null, [Validators.maxLength(10)]],
    });
    this.form.set(formGroup);
  }
}
