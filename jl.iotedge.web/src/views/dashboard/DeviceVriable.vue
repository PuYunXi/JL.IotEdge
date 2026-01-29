<template>
    <Card title="设备采集变量" :loading="loading">
        <div ref="chartRef" :style="{ width, height }"></div>
    </Card>
</template>
<script lang="ts" setup>
import { onMounted, Ref, ref, watch } from 'vue';
import { Card } from 'ant-design-vue';
import { useECharts } from '/@/hooks/web/useECharts';
import { getDeviceVariableCountAsync } from '/@/views/dashboard/dashboard';


const props = defineProps({
    loading: Boolean,
    width: {
        type: String as PropType<string>,
        default: '100%',
    },
    height: {
        type: String as PropType<string>,
        default: '300px',
    },
});

const chartRef = ref<HTMLDivElement | null>(null);
const { setOptions } = useECharts(chartRef as Ref<HTMLDivElement>);

const xAxisData = ref<string | undefined[]>([]);
const seriesData = ref<Number[]>([]);

onMounted(async () => {
    const data = await getDeviceVariableCountAsync();

    xAxisData.value = data.map((item) => item.name);
    seriesData.value = data.map((item) => item.value);

});

watch(
    () => props.loading,
    () => {
        if (props.loading) {
            return;
        }
        setOptions({
            tooltip: {
                trigger: 'axis',
                axisPointer: {
                    lineStyle: {
                        width: 1,
                        color: '#2ec7c9',
                    },
                },
            },
            grid: { left: '1%', right: '1%', top: '2  %', bottom: 0, containLabel: true },
            xAxis: {
                type: 'category',
                data: xAxisData.value,
            },
            yAxis: {
                axisTick: { // 取消刻度线
                    show: false
                },
            },
            series: [
                {
                    data: seriesData.value,
                    type: 'bar',
                    barMaxWidth: 80,
                    color: '#6c70ff',
                    label: {
                        show: true, // 显示值
                        position: 'top' // 将值显示在柱子上方
                    },
                },
            ],
        });
    },
    { immediate: true }
);
</script>