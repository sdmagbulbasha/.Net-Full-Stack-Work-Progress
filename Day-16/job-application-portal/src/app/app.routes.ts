import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { ApplicationFormComponent } from './pages/application-form/application-form.component';
import { ApplicationsComponent } from './pages/applications/applications.component';
import { ApplicationDetailsComponent } from './pages/application-details/application-details.component';
export const routes:Routes=[
{path:'',pathMatch:'full',redirectTo:'home'},
{path:'home',component:HomeComponent},
{path:'apply',component:ApplicationFormComponent},
{path:'applications',component:ApplicationsComponent},
{path:'applications/:id',component:ApplicationDetailsComponent},
{path:'**',redirectTo:'home'}];