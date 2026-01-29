import type { AppRouteModule } from '/@/router/types';

import { LAYOUT } from '/@/router/constant';
import { t } from '/@/hooks/web/useI18n';
const IFrame = () => import('/@/views/sys/iframe/FrameBlank.vue');

const big: AppRouteModule = {
    path: '/big',
    name: 'Big',
    component: LAYOUT,
    redirect: 'https://cloud.ladle-car.com/big/',
    meta: {
        hideChildrenInMenu: true,
        orderNo: 20,
        icon: "carbon:screen",
        title: t('routes.iot.big'),
    },
    children: [
        {
            path: 'https://cloud.ladle-car.com/big/',
            name: 'FourFaith',
            component: IFrame,
            meta: {
                icon: "carbon:screen",
                title: t('routes.iot.big'),
                hideMenu: true,
            },
        }
    ]
};

export default big;
