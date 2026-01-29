import { DashboardServiceProxy ,DeviceServiceProxy} from '/@/services/ServiceProxies';
 
export async function getSystemInfoAsync() {
    const dashboardServiceProxy = new DashboardServiceProxy();
    return dashboardServiceProxy.systemInfo();
}

export async function getSummaryInfoAsync() {
    const dashboardServiceProxy = new DashboardServiceProxy();
    return dashboardServiceProxy.summaryInfo();
}

export async function getDeviceCommnicuationAsync() {
    const deviceServiceProxy = new DeviceServiceProxy();
    return deviceServiceProxy.statusPieChart();
}

export async function getDeviceVariableCountAsync() {
    const deviceServiceProxy = new DeviceServiceProxy();
    return deviceServiceProxy.variableBarChart();
}