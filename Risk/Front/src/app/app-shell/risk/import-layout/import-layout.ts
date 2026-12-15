import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { ImportLayout } from '../../../core/models/ImportLayout';
import { ImportLayoutService } from '../../../services/import-layout.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-import-layout',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './import-layout.html',
  styleUrls: ['./import-layout.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImportLayoutComponent extends RiskPage<ImportLayoutService, ImportLayout> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ImportLayoutService), 'ImportLayout', [
      { key: 'description', label: 'شرح', kind: 'text' },
      { key: 'separator', label: 'جداکننده', kind: 'text' },
      { key: 'fileType', label: 'نوع فایل', kind: 'number' },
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
      description: [null, [Validators.required, Validators.maxLength(50)]],
      separator: [null, [Validators.maxLength(10)]],
      fileType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
