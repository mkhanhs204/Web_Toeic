import { Routes } from '@angular/router';
import { Homepage } from './components/homepage/homepage';
import { AdminLayout } from './admin/admin-layout/admin-layout';
import { AdminDashboard } from './admin/pages/dashboard/dashboard';
import { Userlist } from './admin/pages/usermanager/userlist/userlist';
import { Adduser } from './admin/pages/usermanager/adduser/adduser';
import { Userdetail } from './admin/pages/usermanager/userdetail/userdetail';
import { Testlist } from './admin/pages/testmanager/testlist/testlist';
import { Addtest } from './admin/pages/testmanager/addtest/addtest';
import { Testdetail } from './admin/pages/testmanager/testdetail/testdetail';
import { Updatetest } from './admin/pages/testmanager/updatetest/updatetest';
import { Courselist } from './admin/pages/coursemanager/courselist/courselist';
import { Coursedetail } from './admin/pages/coursemanager/coursedetail/coursedetail';
import { Addcourse } from './admin/pages/coursemanager/addcourse/addcourse';
import { Lessonlist } from './admin/pages/lessonmanager/lessonlist/lessonlist';
import { Lessondetail } from './admin/pages/lessonmanager/lessondetail/lessondetail';
import { Addlesson } from './admin/pages/lessonmanager/addlesson/addlesson';

export const routes: Routes = [
  // USER UI
  {
    path: '',
    component: Homepage
  },

  // ADMIN LAYOUT
  {
    path: 'admin',
    component: AdminLayout,
    children: [
      {
        path: 'dashboard',
        component: AdminDashboard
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
        path: 'tests/:id/detail',
        component: Testdetail
      },
      {
        path: 'tests/:id/update',
        component: Updatetest
      },
      {
        path: 'tests/addtest',
        component: Addtest
      },
      {
        path: 'courses',
        component: Courselist
      },
      {
        path: 'courses/:id',
        component: Coursedetail
      },
      {
        path: 'courses/addcourse',
        component: Addcourse
      },
      {
        path: 'lessons',
        component: Lessonlist
      },
      {
        path: 'lessons/:id',
        component: Lessondetail
      },
      {
        path: 'lessons/addlessons',
        component: Addlesson
      },
    ]

  },

  // Redirect nếu không khớp route
  { path: '**', redirectTo: '' }
];
