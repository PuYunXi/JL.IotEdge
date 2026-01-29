<template>
    <BasicModal title="反向控制" :helpMessage="['写入参数值']" :canFullscreen="false" @ok="submit" @cancel="cancel" okText="执行写入"
        @register="registerModal">
        <BasicForm @register="registerForm">
        </BasicForm>
    </BasicModal>
</template>

<script lang="ts">
import { defineComponent, ref, h } from 'vue';
import { BasicModal, useModalInner } from '/@/components/Modal';
import { BasicForm, useForm } from '/@/components/Form/index';
import { writeAsync } from '.';
import { useI18n } from '/@/hooks/web/useI18n';
import { WriteVariableInputDto } from '/@/services/ServiceProxies';
import Icon from '/@/components/Icon/src/Icon.vue';

export default defineComponent({
    name: 'WriteVariable',
    components: {
        BasicModal,
        BasicForm,
    },
    emits: ['reload', 'register'],
    setup(_, { emit }) {
        const { t } = useI18n();
        const deviceId = ref<string>("");
        const variables = ref<any[]>([]);

        const [registerForm, { getFieldsValue, validate, updateSchema, appendSchemaByField }] = useForm({
            labelWidth: 120,
            schemas: [],
            showActionButtonGroup: false,
        });

        const [registerModal, { changeOkLoading, closeModal }] = useModalInner((data) => {
            deviceId.value = data.deviceId;
            variables.value = data.records;

            console.log('9999999999999999', variables.value);

            appendField(variables.value);
        });

        function appendField(variables: any[]) {

            variables.forEach(variable => {
                appendSchemaByField(
                    {
                        field: variable.name,
                        label: variable.description,
                        component: 'Input',
                        colProps: {
                            span: 18,
                        },
                        renderComponentContent: () => {
                            return {
                                suffix: () => getWriteStatusSuffix('pending')
                            };
                        }
                    },
                    undefined
                );
            });
        }

        function getWriteStatusSuffix(status: string) {

            if (status == 'success')
                return [
                    h(Icon, { icon: 'ant-design:check-outlined', color: '#55d187' }),
                    h('span', { style: { color: '#55d187', marginLeft: '5px' } }, 'success')
                ];
            else if (status == 'pending')
                return [
                    h(Icon, { icon: 'ant-design:exclamation-outlined', color: '#6b64ef' }),
                    h('span', { style: { color: '#6b64ef', marginLeft: '5px' } }, 'pending')
                ];
            else if (status == 'error')
                return [
                    h(Icon, { icon: 'ant-design:close-outlined', color: '#ef6b64' }),
                    h('span', { style: { color: '#ef6b64', marginLeft: '5px' } }, 'error')
                ];
        }

        const submit = async () => {
            try {
                const fieldsValue = getFieldsValue();

                changeOkLoading(true);
                await validate();

                console.log('5555555555', fieldsValue);

                //fieldsValue 是这样的对象 {test_02: '22', test_03: '33'}
                //循环fieldsValue的keyValue
                for (const key in fieldsValue) {
                    if (Object.hasOwnProperty.call(fieldsValue, key)) {
                        const value = fieldsValue[key];

                        console.log('66666', variables.value);

                        //根据field的key 匹配 variables
                        var variable = variables.value.find(v => v.name == key);
                        console.log('777777', variable);

                        console.log('888888', value);
                        var param = new WriteVariableInputDto();
                        param.deviceId = deviceId.value;
                        param.variableId = variable.id
                        param.variableName = variable.name;
                        param.rawValue = value;
                        console.log(param);
                        await writeAsync(param);

                        updateSchema({
                            field: variable.name,
                            renderComponentContent: () => {
                                return {
                                    suffix: () => getWriteStatusSuffix('success')
                                };
                            }
                        });


                    }
                }

                // fieldsValue.forEach(async (field) => {

                // });


                // await resetFields();
                // emit('reload');
                // closeModal();
            } finally {
                changeOkLoading(false);
            }
        };

        const cancel = () => {
            //清空field 清空schema
            updateSchema([]);
            closeModal();
        };

        return {
            registerModal,
            registerForm,
            submit,
            cancel,
            t,
        };
    },
});
</script>

<style lang="less" scoped></style>