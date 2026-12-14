import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { DominoEffect } from '../../../core/models/DominoEffect';
import { DominoEffectService } from '../../../services/domino-effect.service';
import { RiskPage, pageImports } from '../risk-page';

@Component({
  selector: 'app-domino-effect',
  standalone: true,
  imports: [...pageImports],
  templateUrl: '../risk-page.html',
  styleUrl: '../risk-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class DominoEffectComponent extends RiskPage<DominoEffectService, DominoEffect> {
  constructor() {
    super(inject(DominoEffectService), 'DominoEffect', [
      {"key": "title", "label": "عنوان", "kind": "text", "required": true, "limit": 100},
      {"key": "score", "label": "امتیاز", "kind": "number", "min": -2147483648, "max": 2147483647},
      {"key": "ventureType", "label": "نوع ریسک سازمانی", "kind": "number", "min": -32768, "max": 32767}
    ]);
  }
}
