import { DeviceServiceProxy, DeviceGroupServiceProxy, DriverServiceProxy, NameValue, IdInput } from '/@/services/ServiceProxies';

import { FormSchema } from "/@/components/Table";
import { useI18n } from "/@/hooks/web/useI18n";
import { CodeEditor, JsonPreview, MODE } from '/@/components/CodeEditor';
import { h } from 'vue';
import { keyBy } from 'lodash-es';
const { t } = useI18n();

export const createDeviceGroupFormSchema: FormSchema[] = [
  {
    field: "parentDeviceGroupName",
    label: t("routes.iot.parentDeviceGroupName"),
    component: "Input",
    componentProps: {
      disabled: true
    },
    colProps: {
      span: 18
    }
  },
  {
    field: "deviceGroupName",
    label: t("routes.iot.deviceGroupName"),
    component: "Input",
    colProps: {
      span: 18
    }
  },
  {
    field: "parentId",
    label: "",
    component: "Input",
    colProps: {
      span: 18
    },
    ifShow: false
  }
];

export const createDeviceFormSchema: FormSchema[] = [
  {
    field: 'divider-basic',
    component: 'Divider',
    label: t("routes.iot.deviceInfo"),
    colProps: {
      span: 24,
    },
    componentProps: {
      class: 'custom-divider-label'
    },
  },
  {
    field: "code",
    label: t("routes.iot.deviceCode"),
    component: "Input",
    required: true,
    colProps: {
      offset: 2,
      span: 8
    }
  },
  {
    field: "name",
    label: t("routes.iot.deviceName"),
    component: "Input",
    required: true,
    colProps: {
      offset: 2,
      span: 8
    }
  },
  {
    field: 'autoStart',
    component: 'Switch',
    label: t("routes.iot.autoStart"),
    colProps: {
      offset: 2,
      span: 8
    },
  },
  {
    field: 'changeUpload',
    component: 'Switch',
    label: t("routes.iot.changeUpload"),
    colProps: {
      offset: 2,
      span: 8
    },
  },
  {
    field: 'enforcePeriod',
    component: 'InputNumber',
    label: t("routes.iot.enforcePeriod") + 'ms',
    required: true,
    colProps: {
      offset: 2,
      span: 8
    }
  },
  {
    field: 'cmdPeriod',
    component: 'InputNumber',
    label: t("routes.iot.cmdPeriod") + 'ms',
    required: true,
    colProps: {
      offset: 2,
      span: 8
    },
  },
  {
    field: "deviceGroupId",
    label: t("routes.iot.deviceGroupId"),
    component: "Input",
    componentProps: {
    },
    ifShow: false
  },
  {
    field: "deviceId",
    label: t("routes.iot.deviceId"),
    component: "Input",
    componentProps: {
    },
    ifShow: false
  },
  {
    field: 'divider-basic',
    component: 'Divider',
    label: t("routes.iot.deviceCommunication"),
    colProps: {
      span: 24,
    },
    componentProps: {
      class: 'custom-divider-label'
    },
  },
  //插槽驱动选择
  {
    field: 'driverDll',
    label: t('routes.iot.driver'),
    component: 'ApiSelect',
    slot: 'driverSelect',
    colProps: {
      offset: 2,
      span: 8
    },
  },
  {
    field: 'driverConfigs',
    component: 'Input',
    label: t('routes.iot.driverConfig'),
    defaultValue: '',
    render: ({ model, field }) => {
      return h(CodeEditor, {
        value: model[field],
        onChange: (value: string) => {
          model[field] = value;
        },
      });
    },
    colProps: {
      offset: 2,
      span: 20
    },
  },
  {
    field: 'divider-basic',
    component: 'Divider',
    label: t("routes.iot.deviceHandler"),
    colProps: {
      span: 24,
    },
    componentProps: {
      class: 'custom-divider-label',
      orientation: 'right'
    },
  },
  {
    field: 'handlerDll',
    label: t('routes.iot.handler'),
    component: 'ApiSelect',
    slot: 'handlerSelect',
    colProps: {
      offset: 2,
      span: 20
    },
  },
]

export async function getDeviceTreeDataAsync() {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.tree();
}

export async function createDeviceGroupAsync({ param }) {
  const deviceGroupServiceProxy = new DeviceGroupServiceProxy();
  return deviceGroupServiceProxy.create(param);
}

export async function editDeviceGroupAsync({ param }) {
  const deviceGroupServiceProxy = new DeviceGroupServiceProxy();
  return deviceGroupServiceProxy.edit(param);
}


export async function createDeviceAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.create(param);
}

export async function updateDeviceAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.edit(param);
}

export async function deleteDeviceAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.delete(param);
}

export async function deleteDeviceGroupAsync({ param }) {
  const deviceGroupServiceProxy = new DeviceGroupServiceProxy();
  return deviceGroupServiceProxy.delete(param);
}

export async function getDeviceDataAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.get(param);
}

export async function getDeviceHandlerAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.getHandler(param);
}

export async function addDeviceHandlerAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.addHandler(param);
}

export async function removeDeviceHandlerAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.removeHandler(param);
}


export async function getDriverAsync() {
  const result = {
    list: [] as NameValue[],
  };
  const driverServiceProxy = new DriverServiceProxy();
  var data = await driverServiceProxy.listDriver();
  result.list = data;
  return result;
}

export async function getDriverConfigAsync({ param }) {
  const driverServiceProxy = new DriverServiceProxy();
  return driverServiceProxy.jsonConfigs(param);
}
