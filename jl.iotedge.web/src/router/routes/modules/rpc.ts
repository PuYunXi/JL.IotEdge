import type { AppRouteModule } from '/@/router/types';

import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const driver: AppRouteModule = {
  path: '/rpc',
  name: 'Rpc',
  component: LAYOUT,
  redirect: '/rpc/index',
  meta: {
    orderNo: 60,
    icon: 'carbon:ibm-process-mining',
    title: t('routes.iot.rpc'),
    policy: 'IotEdge.Rpc',
    hideChildrenInMenu: true,
  },
  children: [
    {
      path: 'index',
      name: 'Rpc',
      component: () => import('/@/views/iot/rpc/index.vue'),
      meta: {
        affix: true,
        title: t('routes.iot.rpc'),
        hideMenu: true,
        policy: 'IotEdge.Rpc',
      },
    },
  ],
};

export default driver;

