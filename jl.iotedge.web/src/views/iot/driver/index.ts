import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import { DriverServiceProxy, PageDriverInputDto, IdInput, FileParameter } from '/@/services/ServiceProxies';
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
    ifShow: false
  },
  {
    title: t('routes.iot.driverName'),
    dataIndex: 'name',
  },
    {
      title: t('routes.iot.description'),
      dataIndex: 'description',
    },
  {
    title: t('routes.iot.dll'),
    dataIndex: 'dll',
  },
  {
    title: t('routes.iot.version'),
    dataIndex: 'version',
  },
  // {
  //   title: t('routes.iot.assembly'),
  //   dataIndex: 'assembly',
  // },
  {
    title: t('routes.iot.uploadTime'),
    dataIndex: 'uploadTime',
    customRender: ({ text }) => {
          return dateUtil(text).format("YYYY-MM-DD HH:mm:ss");
        }
  }
];


export async function getTableListAsync(params: PageDriverInputDto) {
  const driverServiceProxy = new DriverServiceProxy();
  return driverServiceProxy.page(params);
}

export async function deleteAsync({ id }) {
  const driverServiceProxy = new DriverServiceProxy();
  const request = new IdInput();
  request.id = id;
  await driverServiceProxy.delete(request);
}

export async function uploadDllAsync(file: FileParameter) {
  const driverServiceProxy = new DriverServiceProxy();
  await driverServiceProxy.add(file);
}
