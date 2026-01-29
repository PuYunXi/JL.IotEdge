<template>
  <Card title="快捷导航" v-bind="$attrs">
    <template v-for="item in navItems" :key="item">
      <CardGrid>
        <span class="flex flex-col items-center">
          <Icon :icon="item.icon" color="#7559ff" size="20" />
          <span class="text-md mt-2" @click="go(item.path)">{{ item.title }}</span>
        </span>
      </CardGrid>
    </template>
  </Card>
</template>
<script lang="ts" setup>
import { Card } from 'ant-design-vue';
import { Icon } from '/@/components/Icon';
import { useI18n } from "/@/hooks/web/useI18n";
import { useGo } from '/@/hooks/web/usePage';
const go = useGo();
const { t } = useI18n();
interface NavItem {
  title: string;
  icon: string;
  path: string;
}
 
const navItems: NavItem[] = [
  {
    title: t('routes.iot.device'),
    icon: 'fluent:iot-20-regular',
    path: '/device/index',
  },
  {
    title: t('routes.iot.variable'),
    icon: 'carbon:parameter',
    path: '/variable/index',
  },
  {
    title: t('routes.iot.driver'),
    icon: 'ph:plug',
    path: '/driver/index',
  },
  {
    icon: 'carbon:ibm-process-mining',
    title: 'RPC',
    path: '/rpc/index',
  },
  {
    title: t('routes.admin.user'),
    icon: 'ant-design:user-outlined',
    path: '/admin/abpUser',
  },
  {
    title: t('routes.admin.role'),
    icon: 'ant-design:lock-outlined',
    path: '/admin/abpRole',
  },
];

const CardGrid = Card.Grid;
</script>
