import type { AppRouteModule } from '/@/router/types';

import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const driver: AppRouteModule = {
  path: '/driver',
  name: 'Driver',
  component: LAYOUT,
  redirect: '/driver/index',
  meta: {
    orderNo: 50,
    icon: 'ph:plug',
    title: t('routes.iot.driver'),
    policy: 'IotEdge.Driver',
    hideChildrenInMenu: true,
  },
  children: [
    {
      path: 'index',
      name: 'Driver',
      component: () => import('/@/views/iot/driver/index.vue'),
      meta: {
        affix: true,
        title: t('routes.iot.driver'),
        hideMenu: true,
        policy: 'IotEdge.Driver',
      },
    },
  ],
};

export default driver;

