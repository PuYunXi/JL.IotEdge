
import type { AppRouteModule } from '/@/router/types';

import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const variable: AppRouteModule = {
  path: '/variable',
  name: 'Variable',
  component: LAYOUT,
  redirect: '/variable/index',
  meta: {
    orderNo: 40,
    icon: 'carbon:parameter',
    title: t('routes.iot.variable'),
    policy: 'IotEdge.Variable',
    hideChildrenInMenu: true,
  },
  children: [
    {
      path: 'index',
      name: 'Variable',
      component: () => import('/@/views/iot/variable/index.vue'),
      meta: {
        affix: true,
        title: t('routes.iot.variable'),
        hideMenu: true,
        policy: 'IotEdge.Variable',
      },
    },
  ],
};

export default variable;
