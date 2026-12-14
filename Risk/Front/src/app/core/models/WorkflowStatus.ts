export interface WorkflowOption {
  action:string;
  stage:number;
  title:string;
  receiver:string|null;
}
export interface WorkflowStatus {
  flow:{
    kind:string;
    guid:string;
    stage:number;
    sequence:number;
    assigned:string;
    document:{
      revision:number;
      unit:string|null;
      title:string;
      details:string[];
      blocker:string|null;
      periods:{id:number; title:string}[];
    };
    history:{
      sequence:number; stage:number; decision:string; sender:string; receiver:string;
      date:string; time:string; comment:string|null; targetPeriodId:number|null;
    }[];
  };
  options:WorkflowOption[];
}
export const stages:Record<number,string>={
  1:'ثبت و اصلاح',2:'تأیید مسئول',3:'مسئول واحد',4:'بایگانی',5:'رابط ریسک',
  6:'دبیر کمیته',7:'کمیته عالی ریسک',9:'خاتمه',11:'بازبینی',12:'محیط زیست',13:'ایمنی'
};
