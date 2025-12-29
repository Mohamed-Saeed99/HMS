import {
  Component,
  ElementRef,
  EventEmitter,
  HostListener,
  Input,
  Output,
  ViewChild,
} from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { Subject, Subscription, takeUntil } from 'rxjs';
import { Notifications } from '../../Models/HMS/notifications';
import { NotificationsService } from '../../Services/HMS/notifications.service';
import { NotificationHubService } from '../../Services/HMS/notification-hub.service';
import { animate, style, transition, trigger } from '@angular/animations';
declare var bootstrap: any;

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css'],
  animations: [
    trigger('dropdownAnimation', [
      transition(':enter', [
        style({ opacity: 0, transform: 'translateY(-10px)' }),
        animate(
          '150ms ease-out',
          style({ opacity: 1, transform: 'translateY(0)' })
        ),
      ]),
      transition(':leave', [
        animate(
          '120ms ease-in',
          style({ opacity: 0, transform: 'translateY(-10px)' })
        ),
      ]),
    ]),
  ],
})
export class HeaderComponent {
  currentDate: string = '';
  userProfileImage: string = 'assets/vendors/imgs/avatar.png';
  searchQuery: string = '';
  routeNow: string = '';
  @Input() isCollapsed: boolean = false;
  @Output() sidebarToggled = new EventEmitter<boolean>();
  @ViewChild('notificationWrapper') notificationWrapper!: ElementRef;
  @HostListener('document:click', ['$event'])
  activeMenu: string | null = null;
  activeSubmenuRoute: string = '';
  //
  notifications: any[] = [];
  private subscriptions: Subscription[] = [];
  showNotifications = false;
  unreadCount: number = 0;
  allNotifications: any[] = [];
  showAllModal = false;
  private destroy$ = new Subject<void>();

  constructor(
    private router: Router,
    private notificationsService: NotificationsService,
    private notificationHubService: NotificationHubService
  ) { }

  ngOnInit(): void {
    this.setCurrentDate();
    this.routeNow = this.getArabicRouteName(this.router.url);
    this.router.events.subscribe((event) => {
      if (event instanceof NavigationEnd) {
        this.routeNow = this.getArabicRouteName(event.url);
      }
    });
    // const sub1 = this.notificationsService.getNotifications().subscribe(data => {
    //   this.notifications = data;
    // });
    const userId = Number(sessionStorage.getItem('userId'));
    // if (userId) {
    //   this.notificationHubService.startConnection(userId);
    // }
    // const sub2 = this.notificationHubService.notifications$.subscribe(latestList => {
    //   this.notifications = latestList;
    // });

    // this.subscriptions.push(sub1, sub2);
    this.initializeNotifications();

  }

  setCurrentDate(): void {
    const today = new Date();
    const day = today.getDate();
    const month = today.toLocaleString('ar-EG', { month: 'short' });
    const weekday = today.toLocaleString('ar-EG', { weekday: 'short' });
    this.currentDate = `اليوم، ${weekday} ${day} ${month}`;
  }

  getArabicRouteName(url: string): string {
    let path = url;
    try {
      if (url.includes('://')) {
        const urlObj = new URL(url);
        path = urlObj.pathname;
      }
      path = path.split('?')[0].split('#')[0];
      path = path.startsWith('/') ? path : `/${path}`;
      path = path.endsWith('/') ? path.slice(0, -1) : path;
    } catch (e) {
      console.error('Invalid URL format:', url);
    }
    const doctorsDynamicRoutePattern = /^\/settings\/doctors\/\d+$/;
    if (doctorsDynamicRoutePattern.test(path)) {
      return 'إعدادات الأطباء';
    }
    switch (path) {
      case '/':
      case '/hms/home':
        return 'لوحة البيانات';
      case '/hms/patients/list':
        return 'إدارة المرضى';
      case '/hms/admissions':
        return 'العيادات الداخلية';
      case '/hms/admissions/add-admission':
        return 'العيادات الداخلية';
      case '/hms/appointments':
        return 'العيادات الخارجية';
      case '/hms/appointments/add':
        return 'العيادات الخارجية';
      case '/hms/emergency':
        return 'الطوارئ والاستقبال';
      case '/hms/emergency/add-emergency':
        return 'الطوارئ والاستقبال';
      case '/hms/lab':
        return 'معمل التحاليل';
      case '/hms/lab/add-lab-order':
        return 'معمل التحاليل';
      case '/hms/radiology':
        return 'مركز الأشعة';
      case '/hms/radiology/add-radiology-order':
        return 'مركز الأشعة';
      case '/hms/staff/list':
        return 'إدارة الموظفين';
      case '/hms/staff/add':
        return 'إضافة موظف';
      case '/hms/purchases':
        return 'إدارة المشتريات';
      case '/hms/purchases/purchase-requests':
        return 'طلبات الشراء';
      case '/hms/purchases/price-quotes':
        return 'عروض الأسعار';
      case '/hms/purchases/purchase-orders':
        return 'أوامر التوريد';
      case '/hms/stores-actions':
        return 'إدارة المخازن';
      case '/hms/stores-actions/receive-vouchers':
        return 'أذون الإستلام';
      case '/hms/stores-actions/issue-requests':
        return 'طلبات الصرف';
      case '/hms/stores-actions/issue-vouchers':
        return 'أذون الصرف';
      case '/hms/finance-managment':
        return 'الادارة المالية';
      case '/hms/finance-managment/treasury-index':
        return 'حركة الخزينة';
      case '/hms/finance-managment/add-notice':
        return 'اشعار اضافة';
      case '/hms/finance-managment/deduct-notice':
        return 'اشعار خصم';
      case '/hms/finance-managment/journal-entries':
        return 'قيود اليومية';
      case '/hms/staff':
        return 'الموارد البشرية';
      case '/hms/staff/department-admin':
        return 'إدارة الأقسام';
      case '/hms/staff/job-levels':
        return 'إدارة المستويات الوظيفية';
      case '/hms/staff/job-classification':
        return 'إدارة التصنيف الوظيفي';
      case '/hms/staff/job-management':
        return 'إدارة الوظائف';
      case '/hms/staff/vacations':
        return 'إدارة الاجازات';
      case '/hms/staff/penalties':
        return 'إدارة الجزاءات';
      case '/hms/staff/attendance':
        return 'إدارة الحضور والانصراف';
      case '/hms/reports':
        return 'التقارير';
      case '/hms/system-settings':
        return 'إعدادات النظام';
      case '/hms/system-settings/insurance-companies':
        return 'شركات التأمين';
      case '/hms/system-settings/insurance-companies/add-company':
        return 'إضافة شركة تأمين';
      case '/hms/system-settings/suppliers':
        return 'الموردين';
      case '/hms/system-settings/medical-departments':
        return 'الأقسام الطبية';
      case '/hms/system-settings/medical-services':
        return 'الخدمات الطبية';
      case '/hms/system-settings/doctors':
        return 'إعدادات الأطباء';
      case '/hms/system-settings/doctors/add-doctor':
        return 'إضافة طبيب';
      case '/hms/system-settings/floors':
        return 'الطوابق';
      case '/hms/system-settings/rooms':
        return 'الغرف';
      case '/hms/system-settings/beds':
        return 'الأسرة';
      case '/hms/system-settings/main-groups':
        return 'إدارة المجموعات الرئيسية';
      case '/hms/system-settings/item-groups':
        return 'إدارة محموعات الأصناف';
      case '/hms/system-settings/units':
        return 'إدارة الوحدات';
      case '/hms/system-settings/items':
        return 'إدارة الأصناف';
      case '/hms/settings/medical-services-list':
        return 'إدارة الخدمات الطبية';
      case '/hms/settings/medical-departments-list':
        return 'إدارة الأقسام';
      case '/hms/system-settings/chart-of-accounts':
        return 'شجرة الحسابات';
      case '/hms/system-settings/cost-centers':
        return 'مراكز التكلفة';
      case '/hms/system-settings/fiscal-years':
        return 'إعدادات السنة المالية';
      case '/hms/staff/progression':
        return 'إدارة التدرج الوظيفي';
      case '/hms/staff/classification':
        return 'إدارة التصنيف الوظيفي';
      case '/hms/insurance/insurance-list':
        return 'إدارة التأمينات';
      case '/hms/insurance/add-insurance':
        return 'إضافة وكيل تأمين';
      case '/hms/fin-tree/providers':
        return 'الموردين';
      case '/hms/fin-tree/clients':
        return 'العملاء';
      case '/hms/system-settings/treasuries':
        return 'الخزائن';
      case '/hms/system-settings/banks':
        return 'البنوك';
      case '/hms/fin-tree/accounts':
        return 'الحسابات العامة';
      case '/hms/fin-tree/add-items':
        return 'أذون الإستلام';
      case '/hms/fin-tree/issue-items':
        return 'أذون الصرف';
      case '/hms/fin-tree/issue-request':
        return 'طلبات الصرف';
      case '/hms/fin-tree/fetch-inventory':
        return 'جرد المخازن';
      case '/hms/fin-tree/treasury':
        return 'حركة الخزينة';
      case '/hms/finance-managment/treasury/supply-receipt':
        return 'إيصال توريد';
      case '/hms/finance-managment/treasury/exchange-permission':
        return 'إذن صرف نقدي';
      case '/hms/fin-tree/bank':
        return 'حركة البنوك';
      case '/hms/fin-tree/bank/add-notice':
        return 'إشعار إضافة';
      case '/hms/fin-tree/bank/discount-notice':
        return 'إشعار خصم';
      case '/hms/fin-tree/restrictions':
        return 'قيود اليومية';
      case '/hms/fin-tree/purchase-order':
        return 'أوامر توريد';
      case '/hms/fin-tree/purchase-request':
        return 'طلبات شراء';
      case '/hms/fin-tree/offers':
        return 'عروض أسعار';
      case '/hms/system-settings/stores':
        return 'المخازن';
      case '/hms/system-settings/store-types':
        return 'أنواع المخازن';
      case '/hms/settings/apps-managmement':
        return 'إدارة التطبيقات';
      case '/hms/settings/permissions':
        return 'إدارة الصلاحيات';

      default:
        console.warn('No matching route found for:', path);
        return 'Infinity Clinic';
    }
  }

  toggleSidebar() {
    this.isCollapsed = !this.isCollapsed;
    this.sidebarToggled.emit(this.isCollapsed);
  }

  toggleSubMenu(menu: string) {
    this.activeMenu = menu;
    this.activeSubmenuRoute = this.router.url;
  }
  //

  handleClickOutside(event: Event) {
    const target = event.target as HTMLElement;
    const bellClicked = target.closest('.fa-bell');
    const boxClicked = target.closest('.notification-box');
    if (!bellClicked && !boxClicked) {
      this.showNotifications = false;
    }
  }
  ngOnDestroy(): void {
    this.subscriptions.forEach((s) => s.unsubscribe());
    this.notificationsService.stopConnection();
    // this.notificationHubService.stopConnection();
  }

  // notification

  private initializeNotifications(): void {
    setTimeout(() => {
      const userId = sessionStorage.getItem('userId');
      if (!userId) {
        console.error('❌ User ID not found in sessionStorage');
        return;
      }

      console.log('🔵 Initializing notifications for user:', userId);

      this.notificationsService.startConnection();

      this.notificationsService.unreadCount$
        .pipe(takeUntil(this.destroy$))
        .subscribe((count) => {
          console.log('🔵 Unread count updated in UI:', count);
          this.unreadCount = count;
        });

      this.notificationsService.notifications$
        .pipe(takeUntil(this.destroy$))
        .subscribe((list) => {
          console.log(
            '🔵 Notifications list updated in UI:',
            list.length,
            'items'
          );
          this.notifications = list;
          this.allNotifications = list;
          console.log('🔵 All notifications:', this.allNotifications);
        });
    }, 100);
  }

  openNotification(n: any) {
    if (!n.isRead) {
      this.notificationsService.markAsRead(n.id);
    }

    if (n.url) {
      const path = n.url.startsWith('/') ? `/hms${n.url}` : `/hms/${n.url}`;

      console.log('Navigating to notification URL:', path);
      this.router.navigate([path]).catch(err => console.error('Navigation error:', err));

      this.showNotifications = false;
    }
  }

  markAllNotificationsAsRead() {
    this.notificationsService.markAllAsRead();
  }
  toggleNotifications() {
    this.showNotifications = !this.showNotifications;
  }

  openAllNotifications() {
    const modal = new bootstrap.Modal(
      document.getElementById('notificationModal')!
    );
    modal.show();
  }

  @HostListener('document:click', ['$event'])

  onClickOutside(event: Event) {
    if (
      this.showNotifications &&
      this.notificationWrapper &&
      !this.notificationWrapper.nativeElement.contains(event.target)
    ) {
      this.showNotifications = false;
    }
  }
}
