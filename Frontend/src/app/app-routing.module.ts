import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PolicyListComponent } from './components/policy-list/policy-list.component';
import { PolicyDetailComponent } from './components/policy-detail/policy-detail.component';

const routes: Routes = [
  { path: 'policies', component: PolicyListComponent },
  { path: 'policies/:id', component: PolicyDetailComponent },
  { path: '', redirectTo: '/policies', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
