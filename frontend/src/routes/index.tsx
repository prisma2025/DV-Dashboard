import { lazy } from 'react'
import AppRoute from '../types/App/AppRoute'

const Dashboard = lazy(() => import('../pages/protected/Dashboard'))
const Page404 = lazy(() => import('../pages/protected/404'))
const AdminUsers = lazy(() => import('../pages/protected/AdminUsers'))
const AdminDvs = lazy(() => import('../pages/protected/AdminDvs'))
const AdminCookingGroups = lazy(() => import('../pages/protected/AdminCookingGroups'))
const StaffProject = lazy(() => import('../pages/protected/StaffProject'))
const StaffTeam = lazy(() => import('../pages/protected/StaffTeam'))
const StaffBar = lazy(() => import('../pages/protected/StaffBar'))
const StaffConstruction = lazy(() => import('../pages/protected/StaffConstruction'))
const Orders = lazy(() => import('../pages/protected/Orders'))
const Merch = lazy(() => import('../pages/protected/Merch'))
const Food = lazy(() => import('../pages/protected/Food'))
const FoodConstruction = lazy(() => import('../pages/protected/FoodConstruction'))
const Skills = lazy(() => import('../pages/protected/Skills'))
const CookingGroups = lazy(() => import('../pages/protected/CookingGroups'))
const Presence = lazy(() => import('../pages/protected/Presence'))
const Guests = lazy(() => import('../pages/protected/Guests'))
const StaffFood = lazy(() => import('../pages/protected/StaffFood'))
const Workshops = lazy(() => import('../pages/protected/Workshops'))

const routes: AppRoute[] = [
  {
    path: '/dashboard', // the url
    component: Dashboard, // view rendered
  },
  {
    path: '/404',
    component: Page404,
  },
  {
    path: '/admin/users',
    component: AdminUsers,
  },
  {
    path: '/admin/dvs',
    component: AdminDvs,
  },
  {
    path: '/admin/cooking-groups',
    component: AdminCookingGroups,
  },
  {
    path: '/staff/project',
    component: StaffProject
  },
  {
    path: '/staff/team',
    component: StaffTeam
  },
  {
    path: '/staff/bar',
    component: StaffBar
  },
  {
    path: '/staff/construction',
    component: StaffConstruction
  },
  {
    path: '/orders',
    component: Orders,
  },
  {
    path: '/merch',
    component: Merch,
  },
  {
    path: '/food/general',
    component: Food,
  },
  {
    path: '/food/staff',
    component: StaffFood,
  },
  {
    path: '/food/construction',
    component: FoodConstruction,
  },
  {
    path: '/skills',
    component: Skills,
  },
  {
    path: '/guests',
    component: Guests,
  },
  {
    path: '/workshops',
    component: Workshops,
  },
  {
    path: '/cooking-groups',
    component: CookingGroups,
  },
  {
    path: '/presence',
    component: Presence,
  }
]

export default routes
