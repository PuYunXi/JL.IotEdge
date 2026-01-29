<template>
    <BasicDrawer v-bind="$attrs" :title='varialbleName' @register="register" width="50%">

        <BasicForm @register="registerForm">
            <template #methodSelect="{ model, field }">
                <ApiSelect :api="getMethodForSelect" v-model:value="model[field]" resultField="list" labelField="value"
                    valueField="value" placeholder="请选择" />
            </template>
        </BasicForm>

    </BasicDrawer>
</template>
<script lang="ts">
import { BasicDrawer, useDrawerInner } from '/@/components/Drawer';
import { ref, unref, h, defineComponent } from 'vue';
import { BasicForm, useForm, ApiSelect } from '/@/components/Form/index';
import { updateFormSchema, updateAsync, getMethodAsync } from '.';
import { useI18n } from '/@/hooks/web/useI18n';
import { NameValue } from '/@/services/ServiceProxies';
import { message } from 'ant-design-vue';
const varialbleName = ref<any>('');
const deviceId = ref<string>("");
export default defineComponent({
    components: {
        BasicDrawer,
        BasicForm,
        ApiSelect
    },
    setup() {

        const [register] = useDrawerInner((data) => {
console.log('00000000000',data.record);
            varialbleName.value = data.record.name;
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
                access: data.record.access,
                message: data.record.message
            });

        });

        const [registerForm, { getFieldsValue, validate, setFieldsValue }] = useForm({
            labelWidth: 120,
            compact: false,
            schemas: updateFormSchema,
            showActionButtonGroup: true,
            actionColOptions: {
                span: 24
            },
            showResetButton: false,
            submitButtonOptions: {
                text: '保存',
                onClick: async () => {
                    await submit();
                }
            },
        });

        const getMethodForSelect = async () => {
            if (!deviceId.value) return;

            let result = {
                list: [] as NameValue[]
            };
            var data = await getMethodAsync(deviceId.value);
            result.list = data;
            return result;
        };

        const submit = async () => {
            try {
                const params = getFieldsValue();
                await validate();
                params.deviceId = deviceId.value;
                await updateAsync({ params });

            } finally {
                message.success('保存成功');
            }
        };

        return {
            register,
            varialbleName,
            getMethodForSelect,
            registerForm,
        };
    },
});

</script>