import {Injectable} from '@angular/core';
import {ApplicationData,StoredApplication} from '../models/application.model';
@Injectable({providedIn:'root'})
export class ApplicationService{
private applications:StoredApplication[]=[];
addApplication(data:ApplicationData):StoredApplication{const item:StoredApplication={...structuredClone(data),id:`${Date.now()}-${Math.random().toString(36).slice(2,8)}`,submittedAt:new Date().toISOString()};this.applications=[item,...this.applications];return item}
getAllApplications():StoredApplication[]{return this.applications.map(x=>structuredClone(x))}
getApplicationById(id:string):StoredApplication|undefined{const x=this.applications.find(a=>a.id===id);return x?structuredClone(x):undefined}
deleteApplication(id:string):void{this.applications=this.applications.filter(x=>x.id!==id)}
}