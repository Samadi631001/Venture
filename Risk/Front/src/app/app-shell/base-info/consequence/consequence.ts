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

import { Consequence } from '../../../core/models/Consequence';
import { ModalFormBaseComponent } from '../../../shared/modal/modal-form-base';
import { ModalConfig } from '../../../shared/modal/modal.config';
import { ConsequenceService } from '../../../services/consequence.service';
import { ModalComponent } from "../../../shared/modal/modal";
import { CustomInputComponent } from "../../../shared/custom-controls/custom-input";
import { IconButtonComponent } from "../../../shared/custom-buttons/icon-button";
import { LabelButtonComponent } from "../../../shared/custom-buttons/label-button";
import { NgStyle } from '@angular/common';
import { HasPermissionDirective } from '../../../core/directives/has-permission.directive';

@Component({
  selector: 'app-consequence',
  templateUrl: './consequence.html',
  styleUrls: ['./consequence.css'],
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
export class ConsequenceComponent extends ModalFormBaseComponent<ConsequenceService, Consequence> implements OnInit {
  // Injected services
  private readonly fb = inject(FormBuilder);
  private readonly consequenceService = inject(ConsequenceService);

  constructor() {
    super();
    this.service = this.consequenceService;
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    // Set modal configuration
    const config = this.modalConfig();
    config.size = "medium";
    config.modalTitle = "ایجاد/ویرایش پیامد";
    this.modalConfig.set(config);
  }

  private initializeForm(){
    this.form.set(this.fb.group({
      guid:[''],revision:[0],
      title: [null, [Validators.required, Validators.maxLength(50)]],
      number: [null, [Validators.required]],
      latinDesc: [null, [Validators.maxLength(50)]],
      comment: [null, [Validators.maxLength(200)]],
    }));
  }
}
