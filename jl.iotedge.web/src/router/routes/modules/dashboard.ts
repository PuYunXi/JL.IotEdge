import type { AppRouteModule } from '/@/router/types';
import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const dashboard: AppRouteModule = {
  path: '/dashboard',
  name: 'Dashboard',
  component: LAYOUT,
  redirect: '/dashboard/index',
  meta: {
    orderNo: 10,
    icon: 'ant-design:bank-filled',
    title: t('routes.dashboard.home'),
    hideChildrenInMenu: true,
  },
  children: [
    {
      path: 'index',
      name: 'Dashboard',
      component: () => import('/@/views/dashboard/index.vue'),
      meta: {
        affix: true,
        title: t('routes.dashboard.home'),
        hideMenu: true,
      },
    },
  ],
};

export default dashboard;
