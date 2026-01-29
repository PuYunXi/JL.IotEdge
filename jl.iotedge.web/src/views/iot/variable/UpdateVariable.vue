<template>
    <BasicModal :title="t('common.editText')" :canFullscreen="false" @ok="submit" @cancel="cancel"
      @register="registerModal">
      <BasicForm @register="registerForm">
        <template #methodSelect="{ model, field }">
          <ApiSelect :api="getMethodForSelect"  v-model:value="model[field]" resultField="list" labelField="value" valueField="value" placeholder="请选择" />
        </template>
      </BasicForm>
    </BasicModal>
  </template>
  
  <script lang="ts">
  import { defineComponent, ref } from 'vue';
  import { BasicModal, useModalInner } from '/@/components/Modal';
  import { BasicForm, useForm, ApiSelect } from '/@/components/Form/index';
  import { updateFormSchema, updateAsync, getMethodAsync } from '.';
  import { useI18n } from '/@/hooks/web/useI18n';
  import { NameValue } from '/@/services/ServiceProxies';
 
  export default defineComponent({
    name: 'CreateVariable',
    components: {
      BasicModal,
      BasicForm,
      ApiSelect
    },
    emits: ['reload', 'register'],
    setup(_, { emit }) {
      const { t } = useI18n();
      const deviceId = ref<string>("");
      const [registerForm, { getFieldsValue, resetFields, validate,setFieldsValue }] = useForm({
        labelWidth: 120,
        schemas: updateFormSchema,
        showActionButtonGroup: false,
      });
  
      const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
        deviceId.value = data.deviceId;

        setFieldsValue({
                id: data.record.id,
                index: data.record.index,
                name: data.record.name,
                description: data.record.description,
                address: data.record.address,
                dataType: data.record.dataType,
                endian: data.record.endian,
                method: data.record.method,
                expressions: data.record.expressions,
                access: data.record.access
            });

      });
  
      const submit = async () => {
        try {
          const params = getFieldsValue();
          await validate();
          params.deviceId = deviceId.value;
          changeOkLoading(true);
          await updateAsync({ params });
          emit('reload');
          closeModal();
        } finally {
          changeOkLoading(false);
        }
      };
  
      const getMethodForSelect = async () => {
        if (!deviceId.value) return;
  
        let result= {
          list:[] as NameValue[]
        };
  var data = await getMethodAsync(deviceId.value);
        result.list=data;
        return result;
      };
  
      const cancel = () => {
        resetFields();
        closeModal();
      };
      return {
        registerModal,
        registerForm,
        submit,
        cancel,
        t,
        getMethodForSelect
      };
    },
  });
  </script>
  
  <style lang="less" scoped></style>