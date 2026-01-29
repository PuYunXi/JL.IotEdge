import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import {DeviceServiceProxy, PageDriverInputDto, IdInput,FileParameter } from '/@/services/ServiceProxies';
import { useI18n } from '/@/hooks/web/useI18n';
import { dateUtil } from '/@/utils/dateUtil';
const { t } = useI18n();

export const searchFormSchema: FormSchema[] = [
  {
    field: 'filter',
    label: t('common.key'),
    component: 'Input',
    colProps: {
      span: 6
  },
  },
];

export const tableColumns: BasicColumn[] = [
    {
        title: t('routes.iot.id'),
        dataIndex: 'id',
        ifShow:false
      },
  {
    title: t('routes.iot.deviceName'),
    dataIndex: 'deviceName',
  },
  {
    title: t('routes.iot.startTime'),
    dataIndex: 'startTime',
    customRender: ({ text }) => {
        return dateUtil(text).format("YYYY-MM-DD HH:mm:ss");
      }
  },
  {
    title: t('routes.iot.endTime'),
    dataIndex: 'endTime',
    customRender: ({ text }) => {
        return dateUtil(text).format("YYYY-MM-DD HH:mm:ss");
      }
  },
  {
    title: t('routes.iot.duration'),
    dataIndex: 'duration',
  },
  {
    title: t('routes.iot.method'),
    dataIndex: 'method',
  },
  {
    title: t('routes.iot.params'),
    dataIndex: 'params',
  },
  {
    title: t('routes.iot.isSuccess'),
    dataIndex: 'isSuccess',
  },
  {
    title: t('routes.iot.description'),
    dataIndex: 'description',
  }
];

export async function getTableListAsync(params: PageDriverInputDto) {
  const deviceServiceProxy = new DeviceServiceProxy();
  return deviceServiceProxy.rpcRecord(params);
}