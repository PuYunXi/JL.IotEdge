import { BatchDeleteVariableInput, CellEditVariableInputDto, DeviceServiceProxy, FileParameter, FileServiceProxy, IdInput, VariableServiceProxy, WriteVariableInputDto } from '/@/services/ServiceProxies';
import { BasicColumn } from "/@/components/Table";
import { FormSchema } from "/@/components/Table";
import { useI18n } from "/@/hooks/web/useI18n";
import { dateUtil } from '/@/utils/dateUtil';
const { t } = useI18n();

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('common.key'),
    component: 'Input',
    colProps: {
      offset: 1,
      span: 5
    },
  },
];

export const tableColumns: BasicColumn[] = [
  {
    title: t('routes.iot.index'),
    dataIndex: "id",
    ifShow: false
  },
  {
    title: t('routes.iot.index'),
    dataIndex: "index",
    //width: 40,
    ifShow: false
  },
  {
    title: t('routes.iot.variableName'),
    dataIndex: "name",
    edit: true,
    width: 160,
    align: 'left'
  },
  {
    title: t('routes.iot.description'),
    dataIndex: "description",
    edit: true,
    width: 160,
    align: 'left'
  },
  // {
  //   title: t('routes.iot.method'),
  //   dataIndex: "method",
  //   width: 80,
  // },
  {
    title: t('routes.iot.address'),
    dataIndex: "address",
    edit: true,
    width: 80,
    align: 'left'
  },
  {
    title: t('routes.iot.access'),
    dataIndex: "access",
    width: 50,
    align: 'left'
  },
  {
    title: t('routes.iot.dataType'),
    dataIndex: "dataType",
    width: 90,
    align: 'left',
    // resizable: false //忘记是干嘛的了
    customRender: ({ text }) => {
      if (text === 'Bit') {
        return t('routes.iot.dataType_bit');
      } else if (text === 'Bool') {
        return t('routes.iot.dataType_bool');
      } else if (text === 'UByte') {
        return t('routes.iot.dataType_uByte');
      } else if (text === 'Byte') {
        return t('routes.iot.dataType_byte');
      } else if (text === 'UInt16') {
        return t('routes.iot.dataType_uInt16');
      } else if (text === 'Int16') {
        return t('routes.iot.dataType_int16');
      } else if (text === 'Bcd16') {
        return t('routes.iot.dataType_bcd16');
      } else if (text === 'UInt32') {
        return t('routes.iot.dataType_uInt32');
      } else if (text === 'Int32') {
        return t('routes.iot.dataType_int32');
      } else if (text === 'Float') {
        return t('routes.iot.dataType_float');
      } else if (text === 'Bcd32') {
        return t('routes.iot.dataType_bcd32');
      } else if (text === 'UInt64') {
        return t('routes.iot.dataType_uInt64');
      } else if (text === 'Int64') {
        return t('routes.iot.dataType_int64');
      } else if (text === 'Double') {
        return t('routes.iot.dataType_double');
      } else if (text === 'Ascii') {
        return t('routes.iot.dataType_ascii');
      } else if (text === 'Utf8') {
        return t('routes.iot.dataType_utf8');
      } else if (text === 'DateTime') {
        return t('routes.iot.dataType_dateTime');
      } else if (text === 'TimeStampMs') {
        return t('routes.iot.dataType_timeStampMs');
      } else if (text === 'TimeStampS') {
        return t('routes.iot.dataType_timeStampS');
      } else if (text === 'Gb2312') {
        return t('routes.iot.dataType_gb2312');
      } else if (text === 'Any') {
        return t('routes.iot.dataType_any');
      } else {
        return text;
      }
    }
  },
  {
    title: t('routes.iot.rawValue'),
    dataIndex: "value",
    width: 80,
    align: 'left'
  },
  {
    title: t('routes.iot.processedValue'),
    dataIndex: "processedValue",
    width: 80,
    align: 'left'
  },
  {
    title: t('routes.iot.status'),
    dataIndex: "status",
    width: 50,
    align: 'left'
  },
  {
    title: t('routes.iot.updateTime'),
    dataIndex: "timeStamp",
    width: 100,
    align: 'left'
  },
  {
    title: t('routes.iot.expressions'),
    dataIndex: "expressions",
    edit: true,
    width: 200,
    defaultHidden: true,
    align: 'left'
  },
  {
    title: t('routes.iot.endian'),
    dataIndex: "endian",
    defaultHidden: true,
    align: 'left'
  },
  {
    title: t('routes.iot.expressionsMessage'),
    dataIndex: "message",
    defaultHidden: true,
    align: 'left'
  },
  {
    title: t('routes.iot.more'),
    dataIndex: "more",
    width: 40,

  },
];

export const createFormSchema: FormSchema[] = [
  {
    field: 'index',
    label: t('routes.iot.index'),
    component: 'InputNumber',
    componentProps: {
      min: 0,
      step: 1
    },
    required: true,
    colProps: { span: 24 },
  },
  {
    field: 'name',
    label: t('routes.iot.variableName'),
    component: 'Input',
    required: true,
    colProps: { span: 18 },
  },
  {
    field: 'description',
    label: t('routes.iot.description'),
    component: 'Input',
    required: true,
    colProps: { span: 18 },
  },
  {
    field: 'method',
    label: t('routes.iot.method'),
    component: 'Select',
    slot: 'methodSelect',
    colProps: { span: 18 },
    itemProps: { autoLink: false },
    defaultValue: ' ',
  },
  {
    field: 'address',
    label: t('routes.iot.address'),
    component: 'Input',
    required: true,
    colProps: { span: 18 },
  },
  {
    field: 'access',
    component: 'RadioGroup',
    label: t('routes.iot.access'),
    required: true,
    colProps: {
      span: 24,
    },
    componentProps: {
      options: [
        {
          label: t('routes.iot.access_readOnly'),
          value: '0',
          checked: true
        },
        {
          label: t('routes.iot.access_writeOnly'),
          value: '1',
        },
        {
          label: t('routes.iot.access_readWrite'),
          value: '2',
        }
      ]
    },
  },
  {
    field: 'dataType',
    component: 'Select',
    required: true,
    label: t('routes.iot.dataType'),
    colProps: {
      span: 18,
    },
    componentProps: {
      options: [
        {
          label: t('routes.iot.dataType_bit'),
          value: 'Bit',
        },
        {
          label: t('routes.iot.dataType_bool'),
          value: 'Bool',
        },
        {
          label: t('routes.iot.dataType_uByte'),
          value: 'UByte',
        },
        {
          label: t('routes.iot.dataType_byte'),
          value: 'Byte',
        },
        {
          label: t('routes.iot.dataType_uInt16'),
          value: 'UInt16',
        },
        {
          label: t('routes.iot.dataType_int16'),
          value: 'Int16',
        },
        {
          label: t('routes.iot.dataType_bcd16'),
          value: 'Bcd16',
        },
        {
          label: t('routes.iot.dataType_uInt32'),
          value: 'UInt32',
        },
        {
          label: t('routes.iot.dataType_int32'),
          value: 'Int32',
        },
        {
          label: t('routes.iot.dataType_float'),
          value: 'Float',
        },
        {
          label: t('routes.iot.dataType_bcd32'),
          value: 'Bcd32',
        },
        {
          label: t('routes.iot.dataType_uInt64'),
          value: 'UInt64',
        },
        {
          label: t('routes.iot.dataType_int64'),
          value: 'Int64',
        },
        {
          label: t('routes.iot.dataType_double'),
          value: 'Double',
        },
        {
          label: t('routes.iot.dataType_ascii'),
          value: 'Ascii',
        },
        {
          label: t('routes.iot.dataType_utf8'),
          value: 'Utf8',
        },
        {
          label: t('routes.iot.dataType_dateTime'),
          value: 'DateTime',
        },
        {
          label: t('routes.iot.dataType_timeStampMs'),
          value: 'TimeStampMs',
        },
        {
          label: t('routes.iot.dataType_timeStampS'),
          value: 'TimeStampS',
        },
        {
          label: t('routes.iot.dataType_gb2312'),
          value: 'Gb2312',
        },
        {
          label: t('routes.iot.dataType_any'),
          value: 'Any',
        },
      ],
      placeholder: t('common.chooseText'),
    },
  },
  {
    field: 'endian',
    component: 'RadioGroup',
    label: t('routes.iot.endian'),
    required: true,
    colProps: {
      span: 24,
    },
    componentProps: {
      options: [
        {
          label: t('routes.iot.endian_none'),
          value: '0',
          checked: true
        },
        {
          label: t('routes.iot.endian_big'),
          value: '1',
        },
        {
          label: t('routes.iot.endian_little'),
          value: '2',
        },
        {
          label: t('routes.iot.endian_bigSwap'),
          value: '3',
        },
        {
          label: t('routes.iot.endian_littleSwap'),
          value: '4',
        }
      ]
    },
  },
  {
    field: 'expressions',
    label: t('routes.iot.expressions'),
    component: 'InputTextArea',
    colProps: { span: 24 },
  },
];

export const updateFormSchema: FormSchema[] = [
  {
    field: 'id',
    label: t('routes.iot.id'),
    component: 'Input',
    required: true,
    colProps: { span: 18 },
    ifShow: false
  },
  {
    field: 'index',
    label: t('routes.iot.index'),
    component: 'InputNumber',
    componentProps: {
      min: 0,
      step: 1
    },
    required: true,
    colProps: { span: 24 },
  },
  {
    field: 'name',
    label: t('routes.iot.variableName'),
    component: 'Input',
    required: true,
    colProps: { span: 18 },
  },
  {
    field: 'description',
    label: t('routes.iot.description'),
    component: 'Input',
    required: true,
    colProps: { span: 18 },
  },
  {
    field: 'method',
    label: t('routes.iot.method'),
    component: 'Select',
    slot: 'methodSelect',
    colProps: { span: 18 },
    itemProps: { autoLink: false },
    defaultValue: ' ',
  },
  {
    field: 'address',
    label: t('routes.iot.address'),
    component: 'Input',
    required: true,
    colProps: { span: 18 },
  },
  {
    field: 'access',
    component: 'RadioGroup',
    label: t('routes.iot.access'),
    required: true,
    colProps: {
      span: 24,
    },
    componentProps: {
      options: [
        {
          label: t('routes.iot.access_readOnly'),
          value: 'ReadOnly',
        },
        {
          label: t('routes.iot.access_writeOnly'),
          value: 'WriteOnly',
        },
        {
          label: t('routes.iot.access_readWrite'),
          value: 'ReadWrite',
        }
      ]
    },
  },
  {
    field: 'dataType',
    component: 'Select',
    required: true,
    label: t('routes.iot.dataType'),
    colProps: {
      span: 18,
    },
    componentProps: {
      options: [
        {
          label: t('routes.iot.dataType_bit'),
          value: 'Bit',
        },
        {
          label: t('routes.iot.dataType_bool'),
          value: 'Bool',
        },
        {
          label: t('routes.iot.dataType_uByte'),
          value: 'UByte',
        },
        {
          label: t('routes.iot.dataType_byte'),
          value: 'Byte',
        },
        {
          label: t('routes.iot.dataType_uInt16'),
          value: 'UInt16',
        },
        {
          label: t('routes.iot.dataType_int16'),
          value: 'Int16',
        },
        {
          label: t('routes.iot.dataType_bcd16'),
          value: 'Bcd16',
        },
        {
          label: t('routes.iot.dataType_uInt32'),
          value: 'UInt32',
        },
        {
          label: t('routes.iot.dataType_int32'),
          value: 'Int32',
        },
        {
          label: t('routes.iot.dataType_float'),
          value: 'Float',
        },
        {
          label: t('routes.iot.dataType_bcd32'),
          value: 'Bcd32',
        },
        {
          label: t('routes.iot.dataType_uInt64'),
          value: 'UInt64',
        },
        {
          label: t('routes.iot.dataType_int64'),
          value: 'Int64',
        },
        {
          label: t('routes.iot.dataType_double'),
          value: 'Double',
        },
        {
          label: t('routes.iot.dataType_ascii'),
          value: 'Ascii',
        },
        {
          label: t('routes.iot.dataType_utf8'),
          value: 'Utf8',
        },
        {
          label: t('routes.iot.dataType_dateTime'),
          value: 'DateTime',
        },
        {
          label: t('routes.iot.dataType_timeStampMs'),
          value: 'TimeStampMs',
        },
        {
          label: t('routes.iot.dataType_timeStampS'),
          value: 'TimeStampS',
        },
        {
          label: t('routes.iot.dataType_gb2312'),
          value: 'Gb2312',
        },
        {
          label: t('routes.iot.dataType_any'),
          value: 'Any',
        },
      ],
      placeholder: t('common.chooseText'),
    },
  },
  {
    field: 'endian',
    component: 'RadioGroup',
    label: t('routes.iot.endian'),
    required: true,
    colProps: {
      span: 24,
    },
    componentProps: {
      options: [
        {
          label: t('routes.iot.endian_none'),
          value: 'None',
        },
        {
          label: t('routes.iot.endian_big'),
          value: 'BigEndian',
        },
        {
          label: t('routes.iot.endian_little'),
          value: 'LittleEndian',
        },
        {
          label: t('routes.iot.endian_bigSwap'),
          value: 'BigEndianSwap',
        },
        {
          label: t('routes.iot.endian_littleSwap'),
          value: 'LittleEndianSwap',
        }
      ]
    },
  },
  {
    field: 'expressions',
    label: t('routes.iot.expressions'),
    component: 'InputTextArea',
    colProps: { span: 24 },
  },
  {
    label: t('routes.iot.expressionsMessage'),
    field: "message",
    component: 'InputTextArea',
    colProps: { span: 24 },
    dynamicDisabled: true
  }
];

export async function getDeviceTreeDataAsync() {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.tree();
}

export async function startOrStopAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.startOrStop(param);
}

export async function startOrStopAllAsync({ param }) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.startOrStopAll(param);
}

export async function createAsync({ params }) {
  const variableServiceProxy = new VariableServiceProxy();
  await variableServiceProxy.create(params);
}

export async function getVariableDataAsync({ param }) {
  const variableServiceProxy = new VariableServiceProxy();
  return variableServiceProxy.page(param);
}

export async function getMethodAsync(deviceId: string) {
  const variableServiceProxy = new VariableServiceProxy();
  let param = new IdInput();
  param.id = deviceId;
  return variableServiceProxy.methods(param);
}

export async function updateAsync({ params }) {
  const variableServiceProxy = new VariableServiceProxy();
  await variableServiceProxy.edit(params);
}

export async function deleteAsync({ id }) {
  const variableServiceProxy = new VariableServiceProxy();
  const request = new IdInput();
  request.id = id;
  await variableServiceProxy.delete(request);
}

export async function batchDeleteAsync(param: BatchDeleteVariableInput) {
  const variableServiceProxy = new VariableServiceProxy();
  await variableServiceProxy.batchDelete(param);
}

export async function writeAsync(param: WriteVariableInputDto) {
  const variableServiceProxy = new VariableServiceProxy();
  await variableServiceProxy.write(param);
}

export async function listStatusAsync() {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.listStatus();
}

export async function cellEditAsync(param: CellEditVariableInputDto) {
  const variableServiceProxy = new VariableServiceProxy();
  await variableServiceProxy.cellEdit(param);
}

export function getStatusColor(status?: string) {
  if (!status) {
    return '';
  }
  if (status == "Good") {
    return '#2bdc70';
  }
  if (status == "AddressError") {
    return '#FF5722 ';
  }
  if (status == "MethodError") {
    return '#F44336';
  }
  if (status == "ExpressionError") {
    return '#E91E63';
  }
  if (status == "Bad") {
    return '#FF0000';
  }
  if (status == "UnKnow") {
    return '#9E9E9E';
  }
  return '#9E9E9E';
}

export function getAccessText(access?: string) {
  if (!access) {
    return '';
  }
  if (access == "ReadOnly") {
    return t('routes.iot.access_readOnly');
  }
  if (access == "WriteOnly") {
    return t('routes.iot.access_writeOnly');
  }
  if (access == "ReadWrite") {
    return t('routes.iot.access_readWrite');
  }
  return '';
}

export async function exportAsync(params: IdInput, deviceName: string) {
  const fileServiceProxy = new FileServiceProxy();
  fileServiceProxy.variableExport(params).then(res => {
    const a = document.createElement("a");
    a.href = URL.createObjectURL(res.data);
    let time = Date.now().toString();
    a.download = deviceName + "_" + time + ".xlsx";
    a.click();
  });
}

export function downloadTemplate() {
  const variableServiceProxy = new VariableServiceProxy();
  variableServiceProxy.template().then(res => {
    console.log('template url:', res)
    //让浏览器下载文件
    const a = document.createElement("a");
    a.href = res;
    a.download = "variableTemplate.xlsx";
    a.click();

  });

}

export async function uploadAsync(deviceId: string, type: number, file: FileParameter) {
  const variableServiceProxy = new VariableServiceProxy();
  await variableServiceProxy.import(deviceId, type, file);
}

export async function initAsync(params: IdInput) {
  const variableServiceProxy = new VariableServiceProxy();
  await variableServiceProxy.initDevice(params);
}

