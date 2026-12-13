import {Routes} from '@angular/router';
import {AppShell} from './app-shell/app-shell';
export const routes:Routes=[{path:'',component:AppShell,children:[
  {path:'risk-type',loadComponent:()=>import('./app-shell/base-info/risk-type/risk-type').then(m=>m.RiskTypeComponent)},
  {path:'probability',loadComponent:()=>import('./app-shell/base-info/probability/probability').then(m=>m.ProbabilityComponent)},
  {path:'consequence',loadComponent:()=>import('./app-shell/base-info/consequence/consequence').then(m=>m.ConsequenceComponent)},
  {path:'**',redirectTo:'risk-type'}]}];
