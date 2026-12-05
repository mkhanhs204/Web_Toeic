import { Routes } from '@angular/router';
import { StudyShell } from './study-shell';
import { LearningPage } from './learning-page';

export const studyRoutes: Routes = [{
  path: '', component: StudyShell, children: [
    { path: '', pathMatch: 'full', component: LearningPage, data: { page: 'home' } },
    { path: 'learn/today', component: LearningPage, data: { page: 'today' } },
    { path: 'learn/courses', component: LearningPage, data: { page: 'courses' } },
    { path: 'learn/practice', component: LearningPage, data: { page: 'practice' } },
    { path: 'learn/progress', redirectTo: 'learn/today', pathMatch: 'full' },
    { path: 'program/toeic', redirectTo: 'users/viewcourse/1', pathMatch: 'full' },
    { path: 'program/ielts', redirectTo: 'commingsoon', pathMatch: 'full' },
    { path: 'studio', redirectTo: 'admin/dashboard', pathMatch: 'prefix' },
    { path: 'account/:action', redirectTo: 'login', pathMatch: 'full' }
  ]
}];
