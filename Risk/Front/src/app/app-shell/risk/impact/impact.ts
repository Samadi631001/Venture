import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ModalComponent } from '../../../shared/modal/modal';
import { CustomInputComponent } from '../../../shared/custom-controls/custom-input';
import { Impact } from '../../../core/models/Impact';
import { ImpactService } from '../../../services/impact.service';
import { RiskPage } from '../risk-page';
import { RiskListComponent } from '../risk-list';

@Component({
  selector: 'app-impact',
  standalone: true,
  imports: [RiskListComponent, ModalComponent, ReactiveFormsModule, CustomInputComponent],
  templateUrl: './impact.html',
  styleUrls: ['./impact.css'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ImpactComponent extends RiskPage<ImpactService, Impact> {
  private readonly fb = inject(FormBuilder);

  constructor() {
    super(inject(ImpactService), 'Impact', [
      { key: 'description', label: 'شرح', kind: 'text' },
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
    });
    this.form.set(formGroup);
  }
}
