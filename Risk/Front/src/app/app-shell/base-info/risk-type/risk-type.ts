import { getServiceUrl } from '../../../../environments/environment';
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

import { RiskType } from '../../../core/models/RiskType';
import { ModalFormBaseComponent } from '../../../shared/modal/modal-form-base';
import { ModalConfig } from '../../../shared/modal/modal.config';
import { RiskTypeService } from '../../../services/risk-type.service';
import { ModalComponent } from "../../../shared/modal/modal";
import { CustomInputComponent } from "../../../shared/custom-controls/custom-input";
import { IconButtonComponent } from "../../../shared/custom-buttons/icon-button";
import { LabelButtonComponent } from "../../../shared/custom-buttons/label-button";
import { NgStyle } from '@angular/common';
import { HasPermissionDirective } from '../../../core/directives/has-permission.directive';

@Component({
  selector: 'app-risk-type',
  templateUrl: './risk-type.html',
  styleUrls: ['./risk-type.css'],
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
export class RiskTypeComponent extends ModalFormBaseComponent<RiskTypeService, RiskType> implements OnInit {
  // Injected services
  private readonly fb = inject(FormBuilder);
  private readonly riskTypeService = inject(RiskTypeService);

  constructor() {
    super();
    this.service = this.riskTypeService;
    this.setupComponent();
    this.initializeForm();
  }

  private setupComponent(): void {
    // Set modal configuration
    const config = this.modalConfig();
    config.size = "medium";
    config.modalTitle = "ایجاد/ویرایش انواع ریسک";
    this.modalConfig.set(config);
  }

  readonly units=signal<{guid:string;title:string}[]>([]);
  private http=inject(HttpService);
  override ngOnInit(){
    super.ngOnInit();
    this.http.getAll<{guid:string;title:string}[]>(getServiceUrl() + 'RiskAccess/Units').subscribe(rows=>this.units.set(rows));
  }
  unit(id:string){return this.units().find(x=>x.guid===id)?.title??'—';}
  private initializeForm(){
    this.form.set(this.fb.group({
      guid:[''],revision:[0],
      title: [null, [Validators.required, Validators.maxLength(300)]],
      unitGuid: [null, [Validators.required]],
    }));
  }
}
