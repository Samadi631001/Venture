import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { FormDefinition } from '../../../core/models/FormDefinition';
import { FormDefinitionService } from '../../../services/form-definition.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-form-definition',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class FormDefinitionComponent extends RiskPage<FormDefinitionService, FormDefinition> {
  constructor() {
    super(inject(FormDefinitionService), 'FormDefinition', [
      {"key": "description", "label": "شرح", "kind": "text", "required": true, "limit": 100}
    ]);
  }
}
