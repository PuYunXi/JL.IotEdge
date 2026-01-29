<template>
    <div>
      <BasicTable @register="registerTable" size="small">
     
        <template #bodyCell="{ column, record }">

        <template v-if="column.key === 'isSuccess'">
              <Tag color="success" v-if="record.isSuccess">Success</Tag>
              <Tag color="error" v-if="!record.isSuccess">Failure</Tag>
       </template>
 
</template>>


      </BasicTable>

    </div>
  </template>
    
  <script lang="ts">
  import { defineComponent } from 'vue';
  import { BasicTable, useTable } from '/@/components/Table';
  import { tableColumns, searchFormSchema, getTableListAsync} from '/@/views/iot/rpc/index';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { Tag,Badge } from 'ant-design-vue';

  export default defineComponent({
    name: 'RpcRecord',
    components: {
      BasicTable,
      Tag,
      Badge,
    },
    setup() {
      const { t } = useI18n();
      const [registerTable, { reload }] = useTable({
        columns: tableColumns,
        formConfig: {
          labelWidth: 70,
          schemas: searchFormSchema,
          actionColOptions: {
            span: 18,
          },
        },
        title: '写入记录',
        api: getTableListAsync,
        showTableSetting: true,
        useSearchForm: true,
        bordered: true,
        canResize: true,
        showIndexColumn: true,
        immediate: true,
        scroll: { x: true }
      });
  
      return {
        t,
        registerTable,
        reload
      };
    },
  });
  </script>
    
  <style>
  .ant-table-cell.ant-table-cell-fix-right.ant-table-cell-fix-right-first {
      right: 0 !important;
  }
  </style>