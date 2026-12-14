import { HttpService, RequestConfig } from './http.service';
import {inject} from '@angular/core';
export class ServiceBase {
    protected httpService = inject(HttpService);
    readonly baseUrl:string;
    constructor(controllerName:string){ this.baseUrl='/api/'+controllerName; }
    create<T>(body: any, config = new RequestConfig({ submitted: true })) {
        const path = `${this.baseUrl}/Create`
        return this.httpService.post<T>(path, body, config)
    }

    edit(body: any, config = new RequestConfig({ submitted: true })) {
        const path = `${this.baseUrl}/Edit`
        return this.httpService.post(path, body, config)
    }

    delete(id: any) {
        const path = `${this.baseUrl}/Delete/${id}`
        return this.httpService.post(path, {}, new RequestConfig({ noValidate: true }))
    }

    getForEdit<T>(id: string | number) {
        const path = `${this.baseUrl}/GetForEdit`
        return this.httpService.get<T>(path, id)
    }

    getForCombo<T>() { return this.httpService.getAll<T[]>(this.baseUrl + "/GetForCombo"); }
    getList<T>(){
        return this.httpService.getAll<T>(this.baseUrl+'/GetList');
    }
}
