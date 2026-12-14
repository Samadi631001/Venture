import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { VentureResponsibility } from '../../../core/models/VentureResponsibility';
import { VentureResponsibilityService } from '../../../services/venture-responsibility.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-venture-responsibility',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class VentureResponsibilityComponent extends RiskPage<VentureResponsibilityService, VentureResponsibility> {
  constructor() {
    super(inject(VentureResponsibilityService), 'VentureResponsibility', [

    ]);
  }
}
