import {Component,computed,inject} from '@angular/core';
import {RouterLink,RouterLinkActive} from '@angular/router';
import {SidebarService} from '../../services/framework-services/sidebar.service';
import {SessionStore} from '../../core/auth/session.store';
@Component({selector:'app-sidebar',templateUrl:'./sidebar.html',styleUrl:'./sidebar.css',imports:[RouterLink,RouterLinkActive]})
export class SidebarComponent {
  readonly sidebar=inject(SidebarService);
  readonly session=inject(SessionStore);
  readonly isMenuCollapsed=computed(()=>this.sidebar.isRail());
  readonly toggleTitle=computed(()=>this.isMenuCollapsed()?'باز کردن منو':'جمع کردن منو');
  toggleSidebar(){this.sidebar.toggleSidebar();}
  readonly menu=[{"name": "RiskType", "path": "risk-type", "title": "انواع ریسک"}, {"name": "Probability", "path": "probability", "title": "احتمال"}, {"name": "Consequence", "path": "consequence", "title": "پیامد"}];
}
