import {signal} from '@angular/core';
import {menu,sections,normalize} from '../menu';
import {Router,NavigationEnd} from '@angular/router';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';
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
  readonly query=signal('');
  readonly expanded=signal('');
  readonly groups=computed(()=>sections.map(title=>{
    const pages=menu.filter(x=>x.section===title&&this.session.hasAnyPermission(x.name+'.Read')&&
      normalize(x.title+x.section).includes(normalize(this.query())));
    return {title,pages,icon:pages[0]?.icon};
  }).filter(g=>g.pages.length));
  private router=inject(Router);
  constructor(){
    const update=()=>this.expanded.set(menu.find(x=>'/'+x.path===this.router.url.split('?')[0])?.section||'');
    update();
    this.router.events.pipe(takeUntilDestroyed()).subscribe(e=>{if(e instanceof NavigationEnd){this.query.set('');update();}});
  }
  toggleGroup(section:string){
    if(this.isMenuCollapsed()){this.sidebar.toggleSidebar();this.expanded.set(section);return;}
    this.expanded.update(old=>old===section?'':section);
  }
}
