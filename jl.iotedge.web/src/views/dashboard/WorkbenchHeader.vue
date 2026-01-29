<template>
  <div class="lg:flex">
    <Avatar :src="titleImg" :size="66" class="!mx-auto !block" />
    <div class="md:ml-6 flex flex-col justify-center md:mt-0 mt-2">
      <h1 class="md:text-lg text-md">巨力重工智能控制边缘平台 IotEdge</h1>
      <span class="text-secondary">联系技术支持 support@jhi.cc </span>
    </div>
    <div class="flex flex-1 justify-end md:mt-0 mt-4">
      <div class="flex flex-col justify-center text-right">
        <span class="text-secondary"> 设备 </span>
        <span class="text-3xl text-indigo-700">{{ deviceCount }}</span>
      </div>
      <div class="flex flex-col justify-center text-right md:mx-16 mx-12">
        <span class="text-secondary"> 驱动 </span>
        <span class="text-3xl text-indigo-500">{{ driverCount }}</span>
      </div>
      <div class="flex flex-col justify-center text-right md:mr-10 mr-4">
        <span class="text-secondary"> 处理器 </span>
        <span class="text-3xl text-indigo-500">{{ driverCount + 3 }}</span>
      </div>
      <div class="flex flex-col justify-center text-right md:mr-10 mr-4">
        <span class="text-secondary"> 变量 </span>
        <span class="text-3xl text-indigo-300">{{ variableCount }}</span>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { Avatar } from 'ant-design-vue';
import titleImg from '/@/assets/images/5.png';
import { getSummaryInfoAsync } from '/@/views/dashboard/dashboard';
import { onMounted, ref } from 'vue';

const deviceCount = ref(0);
const driverCount = ref(0);
const handlerCount = ref(0);
const variableCount = ref(0);

onMounted(async () => {
  const summaryInfo = await getSummaryInfoAsync();
  deviceCount.value = summaryInfo.deviceAmount;
  driverCount.value = summaryInfo.driverAmount;
  handlerCount.value = summaryInfo.handlerAmount;
  variableCount.value = summaryInfo.variableAmount;
});

</script>
