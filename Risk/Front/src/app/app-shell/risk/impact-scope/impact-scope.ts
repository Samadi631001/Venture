import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { ImpactScope } from '../../../core/models/ImpactScope';
import { ImpactScopeService } from '../../../services/impact-scope.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-impact-scope',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './impact-scope.html',
  styleUrls: ['./impact-scope.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImpactScopeComponent extends RiskPage<ImpactScopeService, ImpactScope> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ImpactScopeService), 'ImpactScope', [
      { key: 'title', label: 'عنوان', kind: 'text' },
      { key: 'score', label: 'امتیاز', kind: 'number' },
      { key: 'ventureType', label: 'نوع ریسک سازمانی', kind: 'number' },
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
      title: [null, [Validators.required, Validators.maxLength(50)]],
      score: [null, [Validators.min(-2147483648), Validators.max(2147483647), Validators.pattern(/^-?\d+$/)]],
      ventureType: [null, [Validators.min(-32768), Validators.max(32767), Validators.pattern(/^-?\d+$/)]],
    });
    this.form.set(formGroup);
  }
}
