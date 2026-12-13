import {Component,inject,input,output} from '@angular/core';
import {FormsModule} from '@angular/forms';
import {SidebarService} from '../../services/framework-services/sidebar.service';
import {Position,SessionStore} from '../../core/auth/session.store';
@Component({selector:'app-header',templateUrl:'./header.html',styleUrl:'./header.css',imports:[FormsModule]})
export class HeaderComponent {
  readonly sidebar=inject(SidebarService);
  readonly session=inject(SessionStore);
  readonly positions=input.required<Position[]>();
  readonly changePosition=output<Position>();
  readonly today=new Intl.DateTimeFormat('fa-IR',{dateStyle:'full'}).format(new Date());
}
