<template>
  <div>
    <BasicModal :title="t('common.createText')" :canFullscreen="false" @ok="submit" :maskClosable="false"
      @cancel="cancel" @register="registerModal" :minHeight="100" :destroyOnClose="true">
      <BasicForm @register="registerDeviceGroupForm" />
    </BasicModal>
  </div>
</template>

<script lang="ts">
import { defineComponent } from "vue";
import { BasicModal, useModalInner } from "/@/components/Modal";
import { BasicForm, useForm } from "/@/components/Form/index";
import { useI18n } from "/@/hooks/web/useI18n";
import {
  createDeviceGroupFormSchema,
  createDeviceGroupAsync
} from "/@/views/iot/device/index";

export default defineComponent({
  name: "CreateDeviceGroup",
  components: {
    BasicModal,
    BasicForm
  },

  setup(_, { emit }) {
    const { t } = useI18n();
    const [registerModal, { closeModal, changeOkLoading }] = useModalInner((data) => {

      if (data.parent.parentId == "") {
        updateSchema({ field: "parentDeviceGroupName", ifShow: false });
      } else {
        console.log('222',data.parent.parentDeviceGroupName);

        updateSchema({ field: "parentDeviceGroupName", ifShow: true });
        setFieldsValue({
          parentDeviceGroupName: data.parent.parentDisplayName,
          parentId: data.parent.parentId
        });
      }
    });
    const [
      registerDeviceGroupForm,
      { resetFields, getFieldsValue, validate, setFieldsValue, updateSchema }
    ] = useForm({
      labelWidth: 120,
      schemas: createDeviceGroupFormSchema,
      showActionButtonGroup: false
    });
    const submit = async () => {
      try {
        let request = getFieldsValue();

        var param = {
          deviceGroupName: request.deviceGroupName,
          parentId: request.parentId
        };
        changeOkLoading(true);
        await validate();
        await createDeviceGroupAsync({ param });
        resetFields();
        changeOkLoading(false);
        closeModal();
        emit("reload");
      } catch (error) {
        changeOkLoading(false);
      }
    };

    const cancel = () => {
      resetFields();
      // emit('clearSelectedRowKeys');
      closeModal();
    };

    return {
      registerModal,
      registerDeviceGroupForm,
      submit,
      t,
      cancel
    };
  }
});
</script>

<style lang="less" scoped></style>