<template>
    <Card title="设备通信状态" :loading="loading">
        <div ref="chartRef" :style="{ width, height }"></div>
    </Card>
</template>
<script lang="ts" setup>
import { onMounted, Ref, ref, watch } from 'vue';
import { Card } from 'ant-design-vue';
import { useECharts } from '/@/hooks/web/useECharts';
import { getDeviceCommnicuationAsync } from '/@/views/dashboard/dashboard';
import { Int32NameValue } from '/@/services/ServiceProxies';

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

const chartData = ref<Int32NameValue[]>([]);

onMounted(async () => {
    const data = await getDeviceCommnicuationAsync();
    chartData.value = data;
});

watch(
    () => props.loading,
    () => {
        if (props.loading) {
            return;
        }
        setOptions({
            tooltip: {
                trigger: 'item',
            },
            legend: {
                bottom: '1%',
                left: 'center',
            },
            series: [
                {
                    color: [ '#2ec7c9','#6366f1','#fbcb39'],
                    type: 'pie',
                    radius: ['40%', '70%'],
                    avoidLabelOverlap: false,
                    itemStyle: {
                        borderRadius: 10,
                        borderColor: '#fff',
                        borderWidth: 2,
                    },
                    label: {
                        show: false,
                        position: 'center',
                    },
                    emphasis: {
                        label: {
                            show: true,
                            fontSize: '12',
                            fontWeight: 'bold',
                        },
                    },
                    labelLine: {
                        show: false,
                    },
                    data: chartData.value,
                    animationType: 'scale',
                    animationEasing: 'exponentialInOut',
                    animationDelay: function () {
                        return Math.random() * 100;
                    },
                },
            ],
        });
    },
    { immediate: true }
);
</script>