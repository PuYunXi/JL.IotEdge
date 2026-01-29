import type { AppRouteModule } from '/@/router/types';
import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const device: AppRouteModule = {
  path: '/device',
  name: 'Device',
  component: LAYOUT,
  redirect: '/device/index',
  meta: {
    orderNo: 30,
    icon: 'fluent:iot-20-regular',
    title: t('routes.iot.device'),
    policy: 'IotEdge.Device',
    hideChildrenInMenu: true,
  },
  children: [
    {
      path: 'index',
      name: 'Device',
      component: () => import('/@/views/iot/device/index.vue'),
      meta: {
        affix: true,
        title: t('routes.iot.device'),
        policy: 'IotEdge.Device',
        hideMenu: true,
      },
    },
  ],
};

export default device;
