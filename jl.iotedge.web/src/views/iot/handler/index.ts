import { FormSchema } from '/@/components/Table';
import { BasicColumn } from '/@/components/Table';
import { HandlerServiceProxy, PageHandlerInputDto, IdInput, FileParameter, DriverServiceProxy } from '/@/services/ServiceProxies';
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
        title: t('routes.iot.handlerName'),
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

export async function getTableListAsync(params: PageHandlerInputDto) {
    const handlerServiceProxy = new HandlerServiceProxy()
    return handlerServiceProxy.page(params);
}

export async function deleteAsync({ id }) {
    const handlerServiceProxy = new HandlerServiceProxy();
    const request = new IdInput();
    request.id = id;
    await handlerServiceProxy.delete(request);
}

export async function uploadDllAsync(file: FileParameter) {
    const handlerServiceProxy = new HandlerServiceProxy();
    await handlerServiceProxy.add(file);
}
