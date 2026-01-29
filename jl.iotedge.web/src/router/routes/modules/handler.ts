import type { AppRouteModule } from '/@/router/types';

import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';

const handler: AppRouteModule = {
    path: '/handler',
    name: 'Handler',
    component: LAYOUT,
    redirect: '/handler/index',
    meta: {
        orderNo: 50,
        icon: 'fluent:protocol-handler-16-regular',
        title: t('routes.iot.handler'),
        policy: 'IotEdge.Handler',
        hideChildrenInMenu: true,
    },
    children: [
        {
            path: 'index',
            name: 'Handler',
            component: () => import('/@/views/iot/handler/index.vue'),
            meta: {
                affix: true,
                title: t('routes.iot.handler'),
                hideMenu: true,
                policy: 'IotEdge.Handler',
            },
        },
    ],
};

export default handler;

