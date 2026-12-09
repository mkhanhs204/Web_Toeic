import { Routes } from '@angular/router';
import { AdminLayout } from './admin/admin-layout/admin-layout';
import { AdminDashboard } from './admin/pages/dashboard/dashboard';
import { AdminContentHubComponent } from './admin/pages/content-hub/content-hub.component';
import { AdminUploadLevelsComponent } from './admin/pages/upload-studio/upload-levels.component';
import { AdminUploadLessonsComponent } from './admin/pages/upload-studio/upload-lessons.component';
import { AdminUploadVideosComponent } from './admin/pages/upload-studio/upload-videos.component';
import { AdminUploadDocumentsComponent } from './admin/pages/upload-studio/upload-documents.component';
import { Userlist } from './admin/pages/usermanager/userlist/userlist';
import { Adduser } from './admin/pages/usermanager/adduser/adduser';
import { Userdetail } from './admin/pages/usermanager/userdetail/userdetail';
import { Testlist } from './admin/pages/testmanager/testlist/testlist';
import { Courselist } from './admin/pages/coursemanager/courselist/courselist';
import { Coursedetail } from './admin/pages/coursemanager/coursedetail/coursedetail';
import { Addcourse } from './admin/pages/coursemanager/addcourse/addcourse';
import { Lessonlist } from './admin/pages/lessonmanager/lessonlist/lessonlist';
import { Lessondetail } from './admin/pages/lessonmanager/lessondetail/lessondetail';
import { Addlesson } from './admin/pages/lessonmanager/addlesson/addlesson';
import { Levellist } from './admin/pages/levelmanager/levellist/levellist';
import { Addlevel } from './admin/pages/levelmanager/addlevel/addlevel';
import { Leveldetail } from './admin/pages/levelmanager/leveldetail/leveldetail';
import { Login } from './components/login/login';
import { Register } from './components/register/register';
import { adminGuard, authGuard } from './core/guards/auth.guard';
import { CourseviewLevel } from './users/courseview-level/courseview-level';
import { StageDetailComponent } from './users/stage-detail/stage-detail.component';
import { Commingsoon } from './components/commingsoon/commingsoon';
import { Lessonpage } from './users/lessonpage/lessonpage';

import { AddtestComponent } from './admin/pages/testmanager/addtest/addtest';
import { EditTestComponent } from './admin/pages/testmanager/edittest/edittest.component';
import { UploadTestLessonComponent } from './admin/pages/testmanager/upload-test/upload-test-lesson';
import { UploadTestLevelComponent } from './admin/pages/testmanager/upload-test/upload-test-level';


export const routes: Routes = [
  // AUTH ROUTES
  {
    path: 'login',
    component: Login
  },
  {
    path: 'register',
    component: Register
  },
  
  // USER UI
  { path: '', loadChildren: () => import('./study/study.routes').then(m => m.studyRoutes) },
  
  {
    path: 'commingsoon',
    component: Commingsoon
  },
 
  // PUBLIC COURSE OVERVIEW & STAGE DETAIL (syllabus viewable before login)
  {
    path: 'users/viewcourse/:id',
    component: CourseviewLevel
  },
  {
    path: 'users/viewcourse/:id/stage/:stageNumber',
    component: StageDetailComponent
  },

  // PROTECTED USER LEARNING & EXAM ROUTES
  {
    path: 'users',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        component: Lessonpage
      },
      {
        path: 'lessonpage',
        component: Lessonpage
      },
      {
        path: 'start-test/lesson/:lessonId',
        loadComponent: () => import('./users/start-test/start-test.component').then(m => m.StartTestComponent)
      },
      {
        path: 'start-test/level/:levelId',
        loadComponent: () => import('./users/start-test/start-test.component').then(m => m.StartTestComponent)
      },
      {
        path: 'start-test/:testId',
        loadComponent: () => import('./users/start-test/start-test.component').then(m => m.StartTestComponent)
      },
      {
        path: 'viewtestdetail/:testId',
        loadComponent: () => import('./users/viewtestdetail/viewtestdetail.component').then(m => m.ViewdetailsTestComponent)
      },
      {
        path: 'profile',
        loadComponent: () => import('./users/profile/profile.component').then(m => m.ProfileComponent)
      }
    ]
  },
  // ADMIN LAYOUT
  {
    path: 'admin',
    component: AdminLayout,
    canActivate: [adminGuard],
    children: [
      {
        path: 'dashboard',
        component: AdminDashboard
      },
      {
        path: 'content-hub',
        component: AdminContentHubComponent
      },
      {
        path: 'upload/levels',
        component: AdminUploadLevelsComponent
      },
      {
        path: 'upload/lessons',
        component: AdminUploadLessonsComponent
      },
      {
        path: 'upload/videos',
        component: AdminUploadVideosComponent
      },
      {
        path: 'upload/documents',
        component: AdminUploadDocumentsComponent
      },
      {
        path: 'users',
        component: Userlist
      },
      {
        path: 'users/adduser',
        component: Adduser
      },
      {
        path: 'users/:id',
        component: Userdetail
      },
      
      {
        path: 'tests',
        component: Testlist
      },
      {
        path: 'tests/addtest',
        component: AddtestComponent
      },
     
      { path: 'testmanager/edittest/:id', 
      component: EditTestComponent
    },
     {
        path: 'upload-test-lesson',
        component: UploadTestLessonComponent
      },
      {
        path: 'upload-test-level',
        component: UploadTestLevelComponent
      },
      {
        path: 'courses',
        component: Courselist
      },
      {
        path: 'courses/addcourse',
        component: Addcourse
      },
      {
        path: 'courses/:id',
        component: Coursedetail
      },
      
      {
        path: 'lessons',
        component: Lessonlist
      },
      {
        path: 'lessons/addlessons',
        component: Addlesson
      },
      {
        path: 'lessons/:id',
        component: Lessondetail
      },
      
      {
        path: 'levels',
        component: Levellist
      },
      {
        path: 'levels/addlevel',
        component: Addlevel
      },
      {
        path: 'level/:id',
        component: Leveldetail
      },
    ]

  },

  // Redirect nếu không khớp route
  { path: '**', redirectTo: '' }
];
