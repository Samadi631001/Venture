import {HttpService} from '../../../services/framework-services/http.service';
import {
  Component,
  OnInit,
  inject,
  signal,
  ChangeDetectionStrategy
} from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators,
  FormGroup
} from '@angular/forms';

import { Probability } from '../../../core/models/Probability';
import { ModalFormBaseComponent } from '../../../shared/modal/modal-form-base';
import { ModalConfig } from '../../../shared/modal/modal.config';
import { ProbabilityService } from '../../../services/probability.service';
import { ModalComponent } from "../../../shared/modal/modal";
import { CustomInputComponent } from "../../../shared/custom-controls/custom-input";
import { IconButtonComponent } from "../../../shared/custom-buttons/icon-button";
import { LabelButtonComponent } from "../../../shared/custom-buttons/label-button";
import { NgStyle } from '@angular/common';
import { HasPermissionDirective } from '../../../core/directives/has-permission.directive';

@Component({
  selector: 'app-probability',
  templateUrl: './probability.html',
  styleUrls: ['./probability.css'],
  standalone: true,
  imports: [
    ModalComponent,
    CustomInputComponent,
    IconButtonComponent,
    ReactiveFormsModule,
    LabelButtonComponent,
  ],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProbabilityComponent extends ModalFormBaseComponent<ProbabilityService, Probability> implements OnInit {
  // Injected services
  private readonly fb = inject(FormBuilder);
  private readonly probabilityService = inject(ProbabilityService);

  constructor() {
    super();
    this.service = this.probabilityService;
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    // Set modal configuration
    const config = this.modalConfig();
    config.size = "medium";
    config.modalTitle = "ایجاد/ویرایش احتمال";
    this.modalConfig.set(config);
  }

  private initializeForm(){
    this.form.set(this.fb.group({
      guid:[''],revision:[0],
      title: [null, [Validators.required, Validators.maxLength(50)]],
      abbreviation: [null, [Validators.required, Validators.maxLength(1)]],
      latinDesc: [null, [Validators.maxLength(50)]],
      comment: [null, [Validators.maxLength(200)]],
    }));
  }
}
