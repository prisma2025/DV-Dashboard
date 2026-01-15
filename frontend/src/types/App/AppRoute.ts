import { ComponentType, LazyExoticComponent } from "react";

export default interface AppRoute{
    name?: string,
    path: string,
    component?: LazyExoticComponent<ComponentType<any>>,
    icon?: React.ReactNode,
    submenu?: AppRoute[],
    roles?: string[],
  }
  