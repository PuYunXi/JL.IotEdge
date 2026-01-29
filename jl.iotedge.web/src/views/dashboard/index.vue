<template>
  <PageWrapper>
    <template #headerContent>
      <WorkbenchHeader />
    </template>
    <div class="lg:flex">

      <div class="lg:w-1/4 w-full enter-y !mr-4">
        <QuickNav :loading="loading" class="enter-y " />

        <Card title="性能监控" class="md:w-3/3 w-full !my-4">
          <template #extra>
            <Switch 
    v-model:checked="isPolling"
    checked-children="ON"
    un-checked-children="OFF"
    @change="togglePolling"
  />
          </template>
          <Descriptions size="small" :column="1">
            <a-descriptions-item label="系统CPU使用率"><a-progress :percent="systemInfo?.systemCpuUsage" size="small"
                :stroke-color="getStrokeColor(systemInfo?.systemCpuUsage)" /> </a-descriptions-item>
            <a-descriptions-item label="系统内存使用率"><a-progress :percent="systemInfo?.systemMemoryUsage" size="small"
                :stroke-color="getStrokeColor(systemInfo?.systemMemoryUsage)" /> </a-descriptions-item>
            <a-descriptions-item label="应用CPU使用率"><a-progress :percent="systemInfo?.applicationCpuUsage" size="small"
                :stroke-color="getStrokeColor(systemInfo?.applicationCpuUsage)" /> </a-descriptions-item>
            <a-descriptions-item label="应用内存使用率"><a-progress :percent="systemInfo?.applicationMemoryUsage" size="small"
                :stroke-color="getStrokeColor(systemInfo?.applicationMemoryUsage)" /> </a-descriptions-item>
            <a-descriptions-item label="应用使用内存">{{ systemInfo?.applicationMemorySize }} MB</a-descriptions-item>
            <a-descriptions-item label="应用运行时长">{{ systemInfo?.applicationRunTime }}</a-descriptions-item>
          </Descriptions>
        </Card>
        <!-- <VisitSource class="enter-y !my-4" :loading="loading" /> -->
        <!-- <SaleRadar :loading="loading" class="enter-y !my-4" /> -->
      </div>

      <div class="lg:w-1/4 w-full enter-y !mr-4">
        <DeviceCommunication class="enter-y" :loading="loading" />
      </div>

      <div class="lg:w-1/2 w-full enter-y">
        <!-- <DeviceCommunication class="enter-y" :loading="loading" /> -->
        <!-- <ProjectCard :loading="loading" class="enter-y" /> -->
        <!-- <DynamicInfo :loading="loading" class="!my-4 enter-y" /> -->
        <DeviceVriable class="enter-y" :loading="loading" />
      </div>

    </div>
  </PageWrapper>
</template>
<script lang="ts" setup>

import { nextTick, onMounted, onUnmounted, ref } from 'vue';
import { Card, Descriptions,Switch } from 'ant-design-vue';
import { PageWrapper } from '/@/components/Page';
import WorkbenchHeader from './WorkbenchHeader.vue';
import QuickNav from './QuickNav.vue';
import { getSystemInfoAsync } from '/@/views/dashboard/dashboard';
import { SystemInfoDto } from '/@/services/ServiceProxies';
import DeviceCommunication from './DeviceCommunication.vue';
import DeviceVriable from './DeviceVriable.vue';
import * as signalR from '@microsoft/signalr';
import { useGlobSetting } from '/@/hooks/setting';
import { useUserStoreWithOut } from '/@/store/modules/user';
const { wsUrl } = useGlobSetting();
const loading = ref(true);
const systemInfo = ref<SystemInfoDto>();
let connection: signalR.HubConnection;
const isPolling = ref(false)
let pollTimer = null
async function getSystemInfo() {
  const response = await getSystemInfoAsync();
  systemInfo.value = response;
}

const startPolling = () => {
  // 立即执行一次然后按间隔执行
  getSystemInfo()
  pollTimer = setInterval(async () => {
    await getSystemInfo();
  }, 1500)
  isPolling.value = true 
}

const stopPolling = () => {
  if (pollTimer) {
    clearInterval(pollTimer)
    pollTimer = null
    isPolling.value = false
    console.log('Polling stopped')
  }
}

const togglePolling = (checked) => {
  if (checked) {
   startPolling()
  } else {
    stopPolling() 
  }
}

async function connectionsignalR() {
  const userStore = useUserStoreWithOut();
  const token = userStore.getToken;
  connection = new signalR.HubConnectionBuilder()
    .withUrl(wsUrl, {
      accessTokenFactory: () => token,
      skipNegotiation: true,
      transport: signalR.HttpTransportType.WebSockets,
    })
    .withAutomaticReconnect({
      nextRetryDelayInMilliseconds: (retryContext) => {
        //重连规则：重连次数<300：间隔1s;重试次数<3000:间隔3s;重试次数>3000:间隔30s
        const count = retryContext.previousRetryCount / 300;
        if (count < 1) {
          //重试次数<300,间隔1s
          return 1000;
        } else if (count < 10) {
          //重试次数>300:间隔5s
          return 1000 * 5;
        } //重试次数>3000:间隔30s
        else {
          return 1000 * 30;
        }
      },
    })
    .configureLogging(signalR.LogLevel.Debug)
    .build();
  //系统用量信息
  connection.on('ReceiveSystemInfo', receiveSysInfoHandler);
}

function receiveSysInfoHandler(messge: any) {
  console.log("receiveSysInfoHandler:", messge);
  systemInfo.value = messge;

}

function getStrokeColor(percent) {
  if (percent > 70) {
    return '#ff4d4f';
  } else if (percent > 50) {
    return '#faad14';
  } else {
    return '#52c41a';
  }
}

onMounted(async () => {
  await getSystemInfo();
  startPolling();
  // nextTick(() => {
  //   startConnect();
  // });
});

onUnmounted(() => {
  closeConnect();
  stopPolling();
});

//开始连接SignalR
async function startConnect() {
  try {
    connectionsignalR();
    await connection.start();
  } catch (err) {
    console.log(err);
    setTimeout(() => startConnect(), 5000);
  }
}

//关闭SignalR连接
function closeConnect(): void {
  8;
  if (connection) {
    connection.stop();
  }
}

setTimeout(() => {
  loading.value = false;
}, 1500);
 
// setInterval(async () => {
//   await getSystemInfo();
// }, 1500)

</script>
