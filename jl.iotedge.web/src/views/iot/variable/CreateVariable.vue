<template>
  <BasicModal :title="t('common.createText')" :canFullscreen="false" @ok="submit" @cancel="cancel"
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
import { createFormSchema, createAsync, getMethodAsync } from '.';
import { useI18n } from '/@/hooks/web/useI18n';
import { List } from 'ant-design-vue';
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
    const [registerForm, { getFieldsValue, resetFields, validate }] = useForm({
      labelWidth: 120,
      schemas: createFormSchema,
      showActionButtonGroup: false,
    });

    const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
      deviceId.value = data.deviceId;
    });

    const submit = async () => {
      try {
        const params = getFieldsValue();
        // changeOkLoading(true);
        await validate();

        //params加上deviceId
        params.deviceId = deviceId.value;
        await createAsync({ params });
        await resetFields();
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