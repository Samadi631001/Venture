import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { ImportField } from '../../../core/models/ImportField';
import { ImportFieldService } from '../../../services/import-field.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-import-field',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './import-field.html',
  styleUrls: ['./import-field.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImportFieldComponent extends RiskPage<ImportFieldService, ImportField> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ImportFieldService), 'ImportField', [
      { key: 'importLayoutId', label: 'ساختارهای ورود اطلاعات', kind: 'choice', source: 'ImportLayout' },
      { key: 'rowNumber', label: 'ردیف', kind: 'number' },
      { key: 'lName', label: 'نام لاتین', kind: 'text' },
      { key: 'fName', label: 'نام فارسی', kind: 'text' },
      { key: 'fieldType', label: 'نوع فیلد', kind: 'number' },
      { key: 'columnNumber', label: 'شماره ستون', kind: 'number' },
      { key: 'characterCount', label: 'تعداد نویسه', kind: 'number' },
      { key: 'startIndex', label: 'موقعیت شروع', kind: 'number' },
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
      importLayoutId: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      rowNumber: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      lName: [null, [Validators.maxLength(20)]],
      fName: [null, [Validators.maxLength(50)]],
      fieldType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
      columnNumber: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      characterCount: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      startIndex: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
