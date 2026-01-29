<template>
    <div>
        <PageWrapper dense contentFullHeight contentClass="flex" ref="pageRef">

            <div class="bg-white m-4 mr-0 overflow-hidden w-1/4 xl:w-1/5 rounded-lg">
                <BasicTree toolbar search treeWrapperClassName="h-[calc(100%-35px)] overflow-auto" defaultExpandAll
                    :treeData="treeData" @select="handleTreeSelect" :beforeRightClick="getRightMenuList">
                    <template #headerTitle>
                        <!-- <span style="font-weight: 500"> 设备列表 </span> -->
                        <a-button type="primary" size="small" @click="createRootGroup" shape="round">
                            {{ t("routes.iot.createRootGroup") }}
                        </a-button>
                    </template>
                </BasicTree>
            </div>

            <div class="bg-white m-4 p-4 w-3/4 xl:w-4/5 rounded-lg" v-show="showDevice">

                <BasicForm @register="registerDeviceForm">
                    <template #driverSelect="{ model, field }">
                        <ApiSelect :api="getDriverAsync" v-model:value="model[field]" @change="driverChange"
                            resultField="list" labelField="name" valueField="value" placeholder="请选择" />
                    </template>

                    <template #handlerSelect="">
                        <Transfer v-model:target-keys="targetKeys" :data-source="handlerTransferData"
                            :selected-keys="selectedKeys" @change="handleHandlerTransferChange"
                            @selectChange="handleHandlerSelectChange" :titles="['已启用的处理器', '未启用的处理器']"
                            :operations="['移除', '添加']" :list-style="{
                                width: '350px',
                                height: '300px',
                            }">
                            <template #render="item">
                                <div class="handler-item"
                                    :class="{ 'handler-item-enabled': !targetKeys.includes(item.key), 'handler-item-disabled': targetKeys.includes(item.key) }">
                                    <div class="handler-name">{{ item.title }}</div>
                                    <div class="handler-desc" v-if="item.description"> {{ item.description }}</div>
                                    <div class="handler-dll" v-if="item.dll"> {{ item.dll }}</div>
                                </div>
                            </template>
                        </Transfer>
                    </template>
                </BasicForm>

            </div>
            <CreateDeviceGroup @register="registerCreateDeviceGroup" @reload="fetchTreeData" />
        </PageWrapper>
    </div>
</template>
<script lang="ts" setup>

import { PageWrapper } from '/@/components/Page';
import { BasicForm, useForm, ApiSelect } from "/@/components/Form/index";
import { Transfer, Modal, Input } from 'ant-design-vue';
import {
    getDeviceTreeDataAsync, createDeviceFormSchema, createDeviceAsync, updateDeviceAsync,
    deleteDeviceAsync, deleteDeviceGroupAsync, getDeviceDataAsync, getDriverAsync,
    getDriverConfigAsync, getDeviceHandlerAsync, addDeviceHandlerAsync, removeDeviceHandlerAsync,
    editDeviceGroupAsync
} from "/@/views/iot/device/index";
import { useI18n } from "/@/hooks/web/useI18n";
import { onMounted, ref, createVNode } from 'vue';
import { BasicTree, TreeItem, ContextMenuItem } from '/@/components/Tree';
import { useModal } from "/@/components/Modal";
import CreateDeviceGroup from "./CreateDeviceGroup.vue";
import { useMessage } from '/@/hooks/web/useMessage';

// Handler穿梭框相关状态
const handlerTransferData = ref([]);
const targetKeys = ref([]);
const selectedKeys = ref([]);

const showDevice = ref(false);
const [registerCreateDeviceGroup, { openModal: CreateDeviceGroupModal }] = useModal();
const emit = defineEmits(['select']);
const { t } = useI18n();
const { notification } = useMessage();
const treeData = ref<TreeItem[]>([]);
const submit = async () => {
    try {
        await validate();
        const param = getFieldsValue();
        console.log("savedevice", param);

        // var driverConfigs=param.driverConfigs
        // var jsonConfigs =JSON.stringify(driverConfigs);
        //param.driverConfigs=jsonConfigs;
        if (!param.deviceId) {
            console.log("新增", param);
            await createDeviceAsync({ param });
        } else {
            param.id = param.deviceId;
            console.log("更新", param);
            await updateDeviceAsync({ param });
        }

    } finally {

        await fetchTreeData();
        //  await resetFields();
        notification.success({
            message: 'Success',
            description: '保存成功',
        });
    }
};

const [registerDeviceForm, { resetFields, getFieldsValue, validate, setFieldsValue }] = useForm({
    labelWidth: 120,
    schemas: createDeviceFormSchema,
    showActionButtonGroup: true,
    showResetButton: false,
    showSubmitButton: true,
    submitButtonOptions: {
        preIcon: 'ant-design:save-outlined',
        text: t('common.saveText'),
    },
    submitFunc: submit,
    actionColOptions: {
        span: 24,
    },
});

onMounted(async () => {
    await fetchTreeData();
});

async function fetchTreeData() {
    treeData.value = (await getDeviceTreeDataAsync()) as unknown as TreeItem[];
}

//树选择
async function handleTreeSelect(keys, values) {
    var selectTitle = values.node.title.props.name;
    var selectId = keys[0];
    console.log("selectTitle", selectTitle);

    console.log("selectId", selectId);

    let deviceData = await getDeviceDataAsync({ param: { id: selectId } });

    if (deviceData.id == "00000000-0000-0000-0000-000000000000") {
        resetFields();
        showDevice.value = false;
    } else {
        //获取设备处理程序
        const handlerData = await getDeviceHandlerAsync({ param: { id: deviceData.id } });

        handlerTransferData.value = [
            ...handlerData.enableHandlers.map(item => ({
                key: item.id,
                title: item.name,
                description: item.description,
                dll: item.dll,
                disabled: false
            })),
            ...handlerData.notEnableHandlers.map(item => ({
                key: item.id,
                title: item.name,
                description: item.description,
                dll: item.dll,
                disabled: false
            }))
        ];

        // 设置目标keys为未启用的处理器ID（右侧列表显示未启用的处理器）
        targetKeys.value = handlerData.notEnableHandlers.map(item => item.id);

        showDevice.value = true;
        setFieldsValue({
            deviceGroupId: deviceData.deviceGroupId,
            name: deviceData.name,
            code: deviceData.code,
            enforcePeriod: deviceData.enforcePeriod,
            cmdPeriod: deviceData.cmdPeriod,
            autoStart: deviceData.autoStart,
            changeUpload: deviceData.changeUpload,
            deviceId: deviceData.id,
            driverDll: deviceData.driverDll,
            driverConfigs: deviceData.driverConfigs
        });
    }
}

//驱动变化
async function driverChange(value) {
    console.log("driverChange", value);

    let param = {
        driverDll: value
    };

    let res = await getDriverConfigAsync({ param });
    console.log("getDriverConfigAsync", res);
    setFieldsValue({
        driverConfigs: res
    });
}

// 处理Handler穿梭框变更
async function handleHandlerTransferChange(nextTargetKeys, direction, moveKeys) {
    console.log('targetKeys: ', nextTargetKeys);
    console.log('direction: ', direction);
    console.log('moveKeys: ', moveKeys);

    // 更新目标keys
    targetKeys.value = nextTargetKeys;


    if (direction === 'left') {

        for (const key of moveKeys) {
            await addDeviceHandlerAsync({
                param: {
                    deviceId: getFieldsValue().deviceId,
                    handlerId: key
                }
            });
        }
    } else if (direction === 'right') {

        for (const key of moveKeys) {
            await removeDeviceHandlerAsync({
                param: {
                    deviceId: getFieldsValue().deviceId,
                    handlerId: key
                }
            });
        }
    }

    // 显示操作成功提示
    notification.success({
        message: 'Success',
        description: 'Handler配置已更新',
    });
}

// 处理穿梭框选项变更
function handleHandlerSelectChange(sourceSelectedKeys, targetSelectedKeys) {
    console.log('sourceSelectedKeys: ', sourceSelectedKeys);
    console.log('targetSelectedKeys: ', targetSelectedKeys);
    selectedKeys.value = [...sourceSelectedKeys, ...targetSelectedKeys];
}

//树右键菜单
function getRightMenuList(node: any): ContextMenuItem[] {

    if (node.isDevice) {
        return [
            {
                label: '删除',
                handler: () => {
                    deleteDevice(node.key);
                },
                icon: 'pajamas:remove',
            }
        ];
    } else {
        return [
            {
                label: '新增下级组',
                handler: () => {
                    console.log('点击了新增下级组', node);
                    let parent = {
                        parentId: node.key,
                        parentDisplayName: node.title.props.name
                    };
                    createChildGroup(parent);
                },
                icon: 'uil:create-dashboard',
            },
            {
                label: '新增设备',
                handler: () => {
                    console.log('点击了新增设备', node);
                    createDevice(node);
                },
                icon: 'carbon:insert',
            },
            {
                label: '重命名',
                handler: () => {
                    console.log('重命名', node);
                    handleRename(node);
                },
                icon: 'mdi:rename-outline',
            },
            {
                label: '删除',
                handler: () => {
                    console.log('点击了删除', node);
                    deleteDeviceGroup(node.key);
                },
                icon: 'pajamas:remove',
            }
        ];
    }
}

// 新增一级组
function createRootGroup() {
    let parent = {
        parentId: "",
        parentDisplayName: ""
    };
    CreateDeviceGroupModal(true, { parent });
}

// 新增子组
function createChildGroup(parent) {
    CreateDeviceGroupModal(true, { parent });
}

//tree新增组内设备
function createDevice(node) {
    console.log(node);
    resetFields();
    setFieldsValue({
        deviceGroupId: node.key,
    });
    showDevice.value = true;
}

async function deleteDevice(deviceId) {
    console.log(deviceId);
    await deleteDeviceAsync({ param: { id: deviceId } })
    await fetchTreeData();
    notification.error({
        message: 'Error',
        description: '删除成功',
    });
}

async function handleRename(node) {
    const currentName = node.title.props?.name || '';
    const inputValue = ref(currentName);

    Modal.confirm({
        title: '重命名',
        content: () => {
            return createVNode('div', { style: { padding: '20px 0' } }, [
                createVNode(Input, {
                    value: inputValue.value,
                    placeholder: '请输入新的名称',
                    autofocus: true,
                    'onUpdate:value': (value) => {
                        inputValue.value = value;
                    },
                    onPressEnter: () => {
                        Modal.destroyAll();
                        confirmRename(node, inputValue.value);
                    }
                })
            ]);
        },
        okText: '确定',
        cancelText: '取消',
        onOk: () => {
            confirmRename(node, inputValue.value);
        }
    });
}

async function confirmRename(node, name) {
    if (name && name.trim()) {
        try {
            await editDeviceGroupAsync({ param: { id: node.key, deviceGroupName: name.trim() } });
            await fetchTreeData();
            notification.success({
                message: 'Success',
                description: '重命名成功',
            });
        } catch (error) {
            notification.error({
                message: 'Error',
                description: '重命名失败',
            });
        }
    }
}

async function deleteDeviceGroup(deviceGroupId) {
    console.log(deviceGroupId);
    await deleteDeviceGroupAsync({ param: { id: deviceGroupId } })
    await fetchTreeData();
    notification.error({
        message: 'Error',
        description: '删除成功',
    });
}

</script>

<style>
.custom-divider-label .ant-divider-inner-text {
    font-size: 20px !important;
    /* 示例字体大小 */
    color: #7263ed !important;
    /* 示例字体颜色 */

}

.ant-divider {
    border-color: #7263ed !important;
    /* 示例线条颜色 */
}

.handler-item {
    padding: 4px 8px;
    border: 2px solid;
    margin-bottom: 4px;
    border-radius: 4px;
}

.handler-item-enabled {
    border-color: #7263ed;
    background-color: #f3f0ff;
}

.handler-item-disabled {
    border-color: #c8c9cb;
    background-color: #f2f2f2;
}

.handler-name {
    font-weight: bold;
    margin-bottom: 2px;
}

.handler-desc {
    font-size: 12px;
    color: #666;
    margin-bottom: 2px;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}

.handler-dll {
    font-size: 12px;
    color: #999;
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
}
</style>