import { Injectable } from '@angular/core';
import { MenuSidebarItem } from '../Models/Generics/MenuSidebarItem';

@Injectable({
  providedIn: 'root',
})
export class MenueService {
  menus: MenuSidebarItem[] = [
    {
      displayName: 'قائمة المرضى',
      icon: 'fa-solid fa-users',
      route: '/hms/patients/list',
      pageName: 'PatientList',
      isGroup: false,
    },
    {
      displayName: 'الإقامة الداخلية',
      icon: 'fa-solid fa-bed-pulse',
      route: '/hms/admissions',
      pageName: 'Admissions',
      isGroup: false,
    },
    {
      displayName: 'العيادات الخارجية',
      icon: 'fa-solid fa-calendar-check',
      route: '/hms/appointments',
      pageName: 'AppointmentList',
      isGroup: false,
    },
    {
      displayName: 'قسم الطوارئ',
      icon: 'fa-solid fa-truck-medical',
      route: '/hms/emergency',
      pageName: 'Emergency',
      isGroup: false,
    },
    {
      displayName: 'معمل التحاليل',
      icon: 'fa-solid fa-flask-vial',
      route: '/hms/lab',
      pageName: 'Laboratory',
      isGroup: false,
    },
    {
      displayName: 'مركز الأشعة',
      icon: 'fa-solid fa-x-ray',
      route: '/hms/radiology',
      pageName: 'Radiology',
      isGroup: false,
    },

    {
      displayName: 'المشتريات',
      icon: 'fa-solid fa-boxes-stacked',
      isGroup: false,
      route: '/hms/purchases',
      pageName: 'Purchases',
    },
    {
      displayName: 'المخازن',
      icon: 'fa-solid fa-boxes-stacked',
      route: '/hms/stores-actions',
      isGroup: false,
      pageName: 'Stores',
    },
    {
      displayName: 'الإدارة المالية',
      icon: 'fa-solid fa-money-bill-trend-up',
      isGroup: false,
      route: '/hms/finance-managment',
      pageName: 'FinanceManagment',
    },
    {
      displayName: 'الموارد البشرية',
      icon: 'fa-solid fa-users-gear',
      isGroup: false,
      route: '/hms/staff',
      pageName: 'HRManagment',
    },
    {
      displayName: 'التقاير',
      icon: 'fa-solid fa-file-invoice',
      isGroup: false,
      route: '/hms/reports',
      pageName: 'Reports',
    },
    {
      displayName: 'إعدادات النظام',
      icon: 'fa-solid fa-gear',
      isGroup: false,
      route: '/hms/system-settings',
      pageName: 'Settings',
    },
    {
      displayName: 'الإعدادات العامة',
      icon: 'fa-solid fa-gear',
      isGroup: true,
      subMenus: [
        {
          displayName: 'إدارة التطبيقات',
          icon: 'fa-solid fa-circle',
          route: '/hms/settings/apps-managmement',
          pageName: 'AppsManagmement',
        },
        {
          displayName: 'الصلاحيات',
          icon: 'fa-solid fa-circle',
          route: '/hms/settings/permissions',
          pageName: 'Permissions',
        },
      ],
    },
  ];

  getFilteredMenus(): MenuSidebarItem[] {
    const pagesStr = sessionStorage.getItem('pages') ?? '';
    const allowedPages = pagesStr
      .split(',')
      .map((p) => p.trim())
      .filter(Boolean);
    const allowedSet = new Set(allowedPages);

    const filterRecursive = (items: MenuSidebarItem[]): MenuSidebarItem[] => {
      return (items || [])
        .map((menu) => {
          const filteredChildren = menu.subMenus?.length
            ? filterRecursive(menu.subMenus)
            : undefined;

          const hasPage = !!menu.pageName && allowedSet.has(menu.pageName);
          const hasChildren = !!filteredChildren && filteredChildren.length > 0;

          if (!hasPage && !hasChildren) return null;

          return {
            ...menu,
            ...(hasChildren ? { subMenus: filteredChildren } : {}),
          } as MenuSidebarItem;
        })
        .filter((x): x is MenuSidebarItem => x !== null);
    };

    return filterRecursive(this.menus);
  }

  flattenMenuLevels(menuList: MenuSidebarItem[]): MenuSidebarItem[] {
    return menuList.map((menu) => {
      let flatChildren: MenuSidebarItem[] = [];
      if (menu.subMenus && menu.subMenus.length > 0) {
        function collectChildren(items: MenuSidebarItem[]) {
          for (const item of items) {
            const { subMenus, ...rest } = item;
            if (item.route) {
              flatChildren.push({ ...rest, route: item.route, subMenus: [] });
            }

            if (subMenus && subMenus.length > 0) {
              collectChildren(subMenus);
            }
          }
        }
        collectChildren(menu.subMenus);
      }

      return {
        ...menu,
        subMenus: flatChildren.length > 0 ? flatChildren : [],
      };
    });
  }
}
