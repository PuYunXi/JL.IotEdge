<template>
    <div>
      <BasicTable @register="registerTable" size="small" @row-click="rowClick" @expand ="expand">
        <template #toolbar>
          <a-upload name="file" :action="uploadDllFile"
                        :showUploadList="false">
                        <a-button 
                        shape="round"
                        preIcon="iconoir:load-action-floppy" type="success" >{{ t('routes.iot.loadText') }}</a-button>
                    </a-upload>
        </template>
  
        <template #expandedRowRender="{ record }">
        <div class="p-4">
            <a-row  :span="12">
                <a-col :span="12">
                    <span>方法:</span>
                    <CodeEditor style="margin-right: 15px" v-model:value="record.methods" :mode="modeValue" :readonly="true"  />
                </a-col>
                <a-col :span="12">
                    <span>配置:</span>
                    <CodeEditor style="margin-right: 15px" v-model:value="record.configs" :mode="modeValue"  :readonly="true"  />
                </a-col>
            </a-row>


        </div>
 
      </template>

        <template #bodyCell="{ column, record }">
          <template v-if="column.key === 'action'">
            <TableAction stopButtonPropagation :actions="[
            //   {
            //     icon: 'clarity:note-edit-line',
            //     label: t('common.editText'),
            //     onClick: handleEdit.bind(null, record),
            //   },
              {
                icon: 'ant-design:delete-outlined',
                color: 'error',
                label: t('common.delText'),
                popConfirm: {
                  title: t('common.askDelete'),
                  placement: 'left',
                  confirm: handleDelete.bind(null, record),
                },
              }]" />
          </template>
        </template>
      </BasicTable>

      <!-- <UpdateDriver @register="registerUpdateDriverModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" /> -->

    </div>
  </template>
    
  <script lang="ts">
  import { defineComponent, ref } from 'vue';
  import { BasicTable, TableAction, useTable } from '/@/components/Table';
  import { tableColumns, searchFormSchema, getTableListAsync, deleteAsync,uploadDllAsync} from '/@/views/iot/driver/index';
  import { FileParameter } from '/@/services/ServiceProxies';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { useModal } from '/@/components/Modal';
//   import UpdateDriver from './UpdateDriver.vue';
  import { Tag,Badge,Avatar } from 'ant-design-vue';
  import { useMessage } from '/@/hooks/web/useMessage';
  import {  useLoading } from '/@/components/Loading';
  import { CodeEditor, JsonPreview, MODE } from '/@/components/CodeEditor';

  export default defineComponent({
    name: 'Driver',
    components: {
      BasicTable,
      TableAction,
      CodeEditor,
      Tag,
      Badge,
      Avatar
    },
    setup() {
      const { t } = useI18n();
    //   const [registerUpdateDriverModal, { openModal: openUpdateDriverModal }] = useModal();
      const rowDataId = ref<string>("");
        const modeValue = ref<MODE>(MODE.JSON);
      const [registerTable, { reload }] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
          actionColOptions: {
            span: 18,
          },
        },
        title: '驱动列表',
        titleHelpMessage: '点击查看驱动内置方法及配置',
        api: getTableListAsync,
        showTableSetting: true,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
        immediate: true,
        scroll: { x: true },
        actionColumn: {
          title: t('common.action'),
          dataIndex: 'action',
          width:80
        },
        expandRowByClick: true
      });
      const { createMessage } = useMessage();
      const { success, error, warning } = createMessage;
      const [openFullLoading, closeFullLoading] = useLoading({
            tip: 'Please wait...',
        });
 
    function expand(expanded,record){
      console.log(expanded,record)
      let rowData = JSON.parse(JSON.stringify(record))
      rowDataId.value = rowData.id;
    }

      async function rowClick(record) {
        let rowData = JSON.parse(JSON.stringify(record))
        rowDataId.value = rowData.id;
      }

      async function handleDelete(record: Recordable) {
        await deleteAsync({ id: record.id });
        await reload();
      }

      async function uploadDllFile(file: File) {
            let fileParameter: FileParameter = { data: file, fileName: file.name };
                openFullLoading();
                await uploadDllAsync(fileParameter);
                closeFullLoading();
                success("驱动文件载入成功")
                reload();
      }
  
      return {
        t,
        registerTable,
        reload,
        handleDelete,
        rowClick,
        rowDataId,
        uploadDllFile,expand,
        modeValue
      };
    },
  });
  </script>
    
  <style>
  .ant-table-cell.ant-table-cell-fix-right.ant-table-cell-fix-right-first {
      right: 0 !important;
  }
  </style>