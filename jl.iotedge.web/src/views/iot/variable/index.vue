<template>
  <div>
    <PageWrapper dense contentFullHeight contentClass="flex" ref="pageRef">

      <div class="bg-white m-4 mr-0 overflow-hidden w-1/4 xl:w-1/5 rounded-lg">
        <BasicTree toolbar search treeWrapperClassName="h-[calc(100%-35px)] overflow-auto" defaultExpandAll
          :treeData="treeData" @select="handleTreeSelect">
          <template #headerTitle>
            <!-- <span style="font-weight: 500"> 设备列表 </span> -->
            <a-switch :checked="allStart" @change="switchChange" checked-children="全部启动" un-checked-children="全部关停" />
          </template>

          <template #title="item">
            <TreeIcon :icon=item.icon />
            <!-- <span class="mr-1">{{ item.title }} </span> -->

            <span class="mr-1"
              :style="{ color: item.isDevice ? (item.status === 1 ? '#44c871' : item.status === 2 ? '#f54137' : '#000000') : '#000000' }">
              {{ item.title }}
            </span>

            <a-badge v-if="item.isDevice"
              :color="!item.isActive ? '#616161' : item.status == 1 ? '#44c871' : item.status == 2 ? '#f54137' : '#616161'"
              :status="item.isActive ? 'processing' : 'default'" />
            <Tag v-if="item.isDevice && item.isActive && item.status == 2" color="#f54137"> communication failure</Tag>

            <span class="vben-tree__actions">
              <PlayCircleTwoTone class="mr-1" two-tone-color="#44c871" v-if="item.isDevice && !item.isActive"
                @click="startOrStopDevice(item.key, true)" />
              <PauseCircleTwoTone class="mr-1" two-tone-color="#f54137" v-if="item.isDevice && item.isActive"
                @click="startOrStopDevice(item.key, false)" />
            </span>
          </template>
        </BasicTree>
      </div>

      <div class="bg-white m-4 w-3/4 xl:w-4/5 rounded-lg">
        <BasicTable @register="registerTable" :title="tableTitle" size="small" @edit-end="handleEditEnd"
          @edit-cancel="handleEditCancel" :beforeEditSubmit="beforeEditSubmit" :clickToRowSelect="false">

          <!-- <template #headerTop>
      <Alert type="info" show-icon>
        {{ selectionText }}
      </Alert>
    </template> -->

          <template #toolbar>
            <a-button shape="round" preIcon="ant-design:plus-circle-outlined" type="primary"
              @click="openAddVariableModal">
              {{ t("routes.iot.addVariable") }}
            </a-button>

            <a-button shape="round" preIcon="ant-design:pull-request-outlined" type="warning" @click="handleWrite">
              {{ t("routes.iot.reverseControl") }}
            </a-button>

            <a-dropdown placement="bottomLeft">
              <a-button shape="round" preIcon="ant-design:file-excel-outlined" type="success">
                {{ t("routes.iot.importAndExport") }}
              </a-button>

              <template #overlay>
                <a-menu>
                  <a-menu-item>
                    <a target="_blank" rel="noopener noreferrer" @click="handleTemplate">
                      {{ t("routes.iot.downTemplate") }}
                    </a>

                  </a-menu-item>

                  <a-menu-item>
                    <!-- <a target="_blank" rel="noopener noreferrer">
                      {{ t("routes.iot.overwriteImport") }}
                    </a> -->

                    <a-upload name="file" :action="handleOverImport" :showUploadList="false">
                      <a style="color: black;">{{ t("routes.iot.overwriteImport") }} </a>
                    </a-upload>

                  </a-menu-item>

                  <a-menu-item>
                    <!-- <a target="_blank" rel="noopener noreferrer">
                      {{ t("routes.iot.appendImport") }}
                    </a> -->

                    <a-upload name="file" :action="handleAppendImport" :showUploadList="false">
                      <a style="color: black;">{{ t("routes.iot.appendImport") }}</a>
                    </a-upload>

                  </a-menu-item>

                  <a-menu-item>
                    <a target="_blank" rel="noopener noreferrer" @click="handleExport">
                      {{ t("routes.iot.variableExport") }}
                    </a>
                  </a-menu-item>

                </a-menu>
              </template>

            </a-dropdown>

            <a-button shape="round" preIcon="ant-design:delete-outlined" type="danger" @click="handleBatchDelete">
              {{ t("routes.iot.batchDelete") }}
            </a-button>

          </template>>

          <template #bodyCell="{ column, record }">

            <template v-if="column.key === 'access'">
              {{ getAccessText(record.access) }}
            </template>

            <template v-if="column.key === 'status'">
              <span style="font-size: 16px; font-weight: bold;" :id="'status_' + record.id"></span>
            </template>

            <template v-if="column.key === 'value'">
              <span :id="'value_' + record.id"></span>
            </template>

            <template v-if="column.key === 'processedValue'">
              <span style="font-size: 16px; " :id="'processedValue_' + record.id"></span>
            </template>

            <template v-if="column.key === 'timeStamp'">
              <span :id="'time_' + record.id"></span>
            </template>

            <template v-if="column.key === 'more'">
              <a-button type="default" shape="circle" size="small" :icon="h(MoreOutlined)"
                @click="handleMore(record)" />
            </template>

            <!-- <template v-if="column.key === 'action'">
              <TableAction :actions="[
                {
                  icon: 'streamline:interface-arrows-shuffle-multimedia-shuffle-multi-button-controls-media',
                  color: 'success',
                  onClick: handleWrite.bind(null, record),
                },
                {
                  icon: 'clarity:note-edit-line',
                  onClick: handleEdit.bind(null, record),
                },
                {
                  icon: 'ant-design:delete-outlined',
                  color: 'error',
                  popConfirm: {
                    title: t('common.askDelete'),
                    placement: 'left',
                    confirm: handleDelete.bind(null, record),
                  },
                }

              ]" />
            </template> -->
          </template>>

        </BasicTable>
      </div>

    </PageWrapper>
    <CreateVariable @register="registerCreateModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" />
    <UpdateVariable @register="registerUpdateModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" />
    <WriteVariable @register="registerWriteModal" @reload="reload" :bodyStyle="{ 'padding-top': '0' }" />
    <VariableMore @register="registerMoreDrawer" />
  </div>
</template>

<script lang="ts" setup>

import { PageWrapper } from '/@/components/Page';
import { useI18n } from "/@/hooks/web/useI18n";
import { ref, onMounted, onUnmounted, nextTick, h } from "vue";
import { BasicTree, TreeItem } from '/@/components/Tree';
import {
  getDeviceTreeDataAsync, startOrStopAsync, tableColumns, getVariableDataAsync,
  getStatusColor, getAccessText, listStatusAsync, cellEditAsync,
  batchDeleteAsync,
  exportAsync,
  downloadTemplate,
  initAsync,
  uploadAsync,
  startOrStopAllAsync
} from '.';
import { TreeIcon } from '/@/components/Tree/src/TreeIcon';
import { MoreOutlined, PauseCircleTwoTone, PlayCircleTwoTone } from '@ant-design/icons-vue';
import { useMessage } from "/@/hooks/web/useMessage";
import { BatchDeleteVariableInput, BooleanNameValue, CellEditVariableInputDto, FileParameter, IdInput } from '/@/services/ServiceProxies';
import { BasicTable, useTable } from "/@/components/Table";
import CreateVariable from './CreateVariable.vue';
import UpdateVariable from './UpdateVariable.vue';
import WriteVariable from './WriteVariable.vue';
import VariableMore from './VariableMore.vue';
import { useModal } from '/@/components/Modal';
import { message, Alert } from "ant-design-vue";
// import useMqtt from "/@/hooks/web/useMqtt";
// import * as mqtt from "mqtt/dist/mqtt.min";
import * as signalR from '@microsoft/signalr';
import { useUserStoreWithOut } from '/@/store/modules/user';
import { useGlobSetting } from '/@/hooks/setting';
import { dateUtil } from '/@/utils/dateUtil';
import { Tag } from 'ant-design-vue';
import { useDrawer } from '/@/components/Drawer';
import { useLoading } from '/@/components/Loading';

// import { useSignalR } from '/@/hooks/web/useSignalR';
const { wsUrl } = useGlobSetting();
const { t } = useI18n();
const treeData = ref<TreeItem[]>([]);
const allStart = ref<boolean>(false);
const tableTitle = ref<string>("");
let statusData: BooleanNameValue[] = [];
let deviceId: string = "";
let deviceName: string = "";
let connection: signalR.HubConnection;
// const tableData = ref<any[]>([]);
// const tableDataMap = ref(new Map());
const { createConfirm, createMessage } = useMessage();
const [registerCreateModal, { openModal: openCreateModal }] = useModal();
const [registerUpdateModal, { openModal: openUpdateModal }] = useModal();
const [registerWriteModal, { openModal: openWriteModal }] = useModal();
const [registerMoreDrawer, { openDrawer: moreDrawerOpen }] = useDrawer();

const [openFullLoading, closeFullLoading] = useLoading({
  tip: "Loading..."
});

const { success, error, warning } = createMessage;

// const options = {
//   clean: true,
//   clientId: "iot_vue3_" + Math.random().toString(16).substring(2, 8),
//   connectTimeout: 30 * 1000, // ms,
//   host: "127.0.0.1",
//   password: "",
//   port: 5881,
//   protocol: "ws",
//   reconnectPeriod: 6000, // ms
//   username: "",
//   subscription: { topic: "sys/v1/gateway/telemetry/四信/test01", qos: 0 } //需要动态配置
// };

// const data = ref();
// const connection = reactive({
//   protocol: options.protocol,
//   host: options.host,
//   port: options.port,
//   clientId: options.clientId,
//   username: options.username,
//   password: options.password,
//   clean: options.clean,
//   connectTimeout: options.connectTimeout, // ms
//   reconnectPeriod: options.reconnectPeriod // ms
// });
// // //订阅信息设置
// const subscription = ref({
//   topic: options.subscription.topic, //需要动态配置
//   qos: options.subscription.qos as mqtt.QoS
// });
// let client = ref({
//   connected: false
// } as mqtt.MqttClient);
// const receivedMessages = ref("");
// const subscribedSuccess = ref(false);
// const btnLoadingType = ref("");
// const retryTimes = ref(0);
// // //初始化数据
// const initData = () => {
//   client.value = {
//     connected: false
//   } as mqtt.MqttClient;
//   retryTimes.value = 0;
//   btnLoadingType.value = "";
//   subscribedSuccess.value = false;
// };
// const handleOnReConnect = () => {
//   retryTimes.value += 1;
//   if (retryTimes.value > 5) {
//     try {
//       client.value.end();
//       initData();
//       console.log("connection maxReconnectTimes limit, stop retry");
//     } catch (error) {
//       console.log("handleOnReConnect catch error:", error);
//     }
//   }
// };
// // // 创建连接
// const createConnection = () => {
//   try {
//     btnLoadingType.value = "connect";
//     const { protocol, host, port, ...options } = connection;
//     const connectUrl = `${protocol}://${host}:${port}/mqtt`;
//     client.value = mqtt.connect(connectUrl, options);

//     if (client.value.on) {
//       client.value.on("connect", () => {
//         btnLoadingType.value = "";
//         console.log("connection successful");
//       });
//       client.value.on("reconnect", handleOnReConnect);
//       client.value.on("error", (error: any) => {
//         console.log("connection error:", error);
//       });
//       client.value.on("message", (topic: string, message: any) => {
//         receivedMessages.value = receivedMessages.value.concat(message.toString());
//         data.value = JSON.parse(message); //将接收的message JSON对象转成js对象
//         console.log("Topic:", topic, "ReceiveData:", data.value);
//         //updateTableDataSource(data.value)
//         refeshValue(data.value);
//       });
//     }
//   } catch (error) {
//     btnLoadingType.value = "";
//     console.log("mqtt.connect error:", error);
//   }
// };
// //订阅消息
// const doSubscribe = (topicStr: string) => {
//   btnLoadingType.value = "subscribe";
//   const { topic, qos } = subscription.value;
//   client.value.subscribe(topicStr, { qos }, (error: Error, granted: mqtt.ISubscriptionGrant[]) => {
//     btnLoadingType.value = "";
//     if (error) {
//       console.log("subscribe error:", error);
//       return;
//     }
//     subscribedSuccess.value = true;
//     console.log("subscribe successfully:", granted);
//   });
// };
// //关闭连接
// const destroyConnection = () => {
//   if (client.value.connected) {
//     btnLoadingType.value = "disconnect";
//     try {
//       client.value.end(false, () => {
//         initData();
//         console.log("disconnected successfully");
//       });
//     } catch (error) {
//       btnLoadingType.value = "";
//       console.log("disconnect error:", error);
//     }
//   }
// };

//开始连接SignalR
async function startConnect() {
  try {
    connectionsignalR();
    await connection.start();
  } catch (err) {
    console.log(err);
    setTimeout(() => startConnect(), 5000);
  }
}

//关闭SignalR连接
function closeConnect(): void {
  8;
  if (connection) {
    connection.stop();
  }
}

async function connectionsignalR() {
  const userStore = useUserStoreWithOut();
  const token = userStore.getToken;
  connection = new signalR.HubConnectionBuilder()
    .withUrl(wsUrl, {
      accessTokenFactory: () => token,
      skipNegotiation: true,
      transport: signalR.HttpTransportType.WebSockets,
    })
    .withAutomaticReconnect({
      nextRetryDelayInMilliseconds: (retryContext) => {
        //重连规则：重连次数<300：间隔1s;重试次数<3000:间隔3s;重试次数>3000:间隔30s
        const count = retryContext.previousRetryCount / 300;
        if (count < 1) {
          //重试次数<300,间隔1s
          return 1000;
        } else if (count < 10) {
          //重试次数>300:间隔5s
          return 1000 * 5;
        } //重试次数>3000:间隔30s
        else {
          return 1000 * 30;
        }
      },
    })
    .configureLogging(signalR.LogLevel.Debug)
    .build();

  //变量数据变化
  connection.on('ReceiveDeviceVariableChangeAsync', receiveDeviceVariableChangeHandler);
  //变量初始化
  connection.on('ReceiveDeviceAllVariableAsync', receiveDeviceAllVariableHandler);
}

function receiveDeviceVariableChangeHandler(messge: any) {
  console.log("DataChange:", messge);

  //如果data里的设备名不是选择的设备直接返回
  if (messge.deviceName != deviceName) {
    return;
  }
  refeshValue(messge.variable);
}

function receiveDeviceAllVariableHandler(messge: any) {
  console.log("DataInit:", messge);
  //如果data里的设备名不是选择的设备直接返回
  if (messge.deviceName != deviceName) {
    return;
  }

  //循环message的variables刷新值
  for (let i = 0; i < messge.variables.length; i++) {
    const element = messge.variables[i];
    refeshValue(element);
  }

}

async function fetchTreeData() {
  treeData.value = (await getDeviceTreeDataAsync()) as unknown as TreeItem[];
}

onMounted(async () => {
  await fetchTreeData();

  nextTick(() => {
    //createConnection();
    //signalR
    startConnect();
  });

});

// //组件销毁前断开连接
onUnmounted(() => {
  console.log("页面销毁前断开连接------");
  closeConnect();
});

async function handleTreeSelect(keys, values) {
  var selectTitle = values.node.title.props.name;
  var selectId = keys[0];
  console.log("selectTitle", selectTitle);
  console.log("selectId", selectId);

  if (keys.length > 0) {
    deviceId = keys[0];
    deviceName = selectTitle;
    tableTitle.value = "设备[" + selectTitle + "]变量"
    await reload();
    const request = new IdInput();
    request.id = deviceId;
    await initAsync(request);

  } else {
    deviceId = "";
  }
}

const getTableDataAsync = async () => {
  if (deviceId) {
    let param = {
      deviceId: deviceId
    }
    // tableData.value = (await getVariableDataAsync({ param })).items;
    // tableData.value.forEach((item) => {
    //   tableDataMap.value.set(item.id, item);
    // });

    return await getVariableDataAsync({ param });
  }
};

const [registerTable, { reload, getSelectRowKeys, getSelectRows }] = useTable({
  columns: tableColumns,

  titleHelpMessage: '配置变量的地址',
  api: getTableDataAsync,
  //dataSource: tableData,
  showTableSetting: true,
  tableSetting: { fullScreen: true },
  useSearchForm: false,
  bordered: true,
  canResize: true,
  //autoCreateKey: false,// 在自动生成key的时候, dataSource丢失了响应性
  showIndexColumn: false,
  // scroll: { x: true },
  pagination: false,
  // actionColumn: {
  //   width: 150,
  //   title: t("common.action"),
  //   dataIndex: "action",
  //   fixed: 'right',
  // },
  immediate: true,
  rowKey: 'id',
  rowSelection: {
    type: 'checkbox',
  },
  showSelectionBar: true, // 显示多选状态栏
});

async function startOrStopDevice(key, start) {
  console.log("startOrStopDevice", key, start);
  let param = {
    id: key,
    autoStart: start
  }
  await startOrStopAsync({ param });
  await fetchTreeData();
}

function openAddVariableModal() {
  if (deviceId) {
    openCreateModal(true, {
      deviceId: deviceId,
    });
  } else {
    message.error("请先选择设备");
  }
}

const handleBatchDelete = async () => {
  var keys = getSelectRowKeys();
  console.log("handleBatchDelete", keys);

  if (keys.length == 0) {
    message.error(t("common.pleaseSelectToDelete"));
  }
  else {
    let msg = t("common.askDelete");
    createConfirm({
      iconType: "warning",
      title: t("common.tip"),
      content: msg,
      onOk: async () => {
        let request = new BatchDeleteVariableInput();
        request.ids = keys;
        request.deviceId = deviceId;
        await batchDeleteAsync(request);
        await reload();
      }
    });
  }

};

function handleWrite() {
  console.log("write")
  var rows = getSelectRows();
  console.log("handleWrite", rows);
  if (rows.length != 0) {
    openWriteModal(true, {
      deviceId: deviceId,
      records: rows,
    });
  }
  else {
    message.error(t("common.pleaseSelectToWrite"));
  }
}

function handleTemplate() {
  downloadTemplate();
}

function handleMore(record: Recordable) {
  if (deviceId) {
    moreDrawerOpen(true, {
      deviceId: deviceId,
      record: record,
    });
  }
}

async function handleExport() {
  openFullLoading();

  let param = new IdInput()
  param.id = deviceId;

  if (deviceId == null || deviceId == "") {
    message.error("请先选择设备");
  }

  await exportAsync(param, deviceName);
  closeFullLoading();
}

async function handleOverImport(file: File) {
  await uploadExcelFile(file, 1);
}

async function handleAppendImport(file: File) {
  await uploadExcelFile(file, 2);
}

async function uploadExcelFile(file: File, type: number) {

  if (deviceId == null || deviceId == "") {
    message.error("请先选择设备");
  }
  let fileParameter: FileParameter = { data: file, fileName: file.name };

  if (deviceId) {
    openFullLoading();
    await uploadAsync(deviceId, type, fileParameter);
    closeFullLoading();
    success("设备变量导入成功")
    reload();
  }
  else {
    warning("请先设备后再上传")
  }
}

async function beforeEditSubmit({ record, index, key, value }) {
  console.log('单元格数据正在准备提交', { record, index, key, value });
  let param = new CellEditVariableInputDto();
  param.columnName = key;
  param.id = record.id;
  param.value = value;
  await cellEditAsync(param);
}

function handleEditCancel() {
  console.log('cancel');
}

function handleEditEnd({ record, index, key, value }: Recordable) {
  console.log(record, index, key, value);
  return false;
}

function updateTreeDataSource(data: BooleanNameValue) {

  //根据name匹配treeData的title
  const item = findNodeByTitle(treeData.value, data.name);
  //console.log(item);
  if (item) {
    item.status = data.value ? 1 : 2;
  }

}

function findNodeByTitle(treeData: TreeItem[], title: string): TreeItem | null {
  for (const node of treeData) {
    if (node.title === title) {
      return node;
    }

    if (node.children) {
      const result = findNodeByTitle(node.children, title);
      if (result) {
        return result;
      }
    }
  }

  return null;
}

function refeshValue(data: any) {

  var valueDom = document.getElementById('value_' + data.variableId)
  var processedValueDom = document.getElementById('processedValue_' + data.variableId)
  var timeDom = document.getElementById('time_' + data.variableId)
  var statusDom = document.getElementById('status_' + data.variableId)

  if (valueDom) {
    valueDom.textContent = data.value;
  }

  if (processedValueDom) {
    processedValueDom.textContent = data.processedValue;
  }

  if (timeDom) {
    var time = dateUtil(data.time).format("YYYY-MM-DD HH:mm:ss");
    //console.log('8888888888888',data.time,time)
    timeDom.textContent = time;
  }

  if (statusDom) {
    statusDom.style.color = getStatusColor(data.status);
    statusDom.textContent = data.status;
  }

}

//刷新设备连接状态
setInterval(async () => {
  statusData = await listStatusAsync();
  // console.log("statusData", statusData);
  //await fetchTreeData();

  //循环statusData 执行 updateTreeDataSource
  statusData && statusData.forEach((item) => {
    updateTreeDataSource(item);
  });

}, 5000)

// function getDeviceCommunicationStatus(active: boolean) {

//   if (active) {
//     return "processing";
//   }
//   else {
//     return "default";
//   }

// }

// function getDeviceCommunicationColor(deviceName: string,active: boolean) {

//   if (!active) {
//     return "gray";
//   }
//   else {
//     var item = statusData.value.find(x => x.name ==deviceName);
//     if (item) {
//       if (item.value) {
//         return '#56c773'
//       }
//       else {
//         return '#f54137'
//       }
//     } else {
//       return "gray";
//     }

//   }

// }
async function switchChange(checked: boolean) {
  console.log("switchChange", checked);
  allStart.value = checked
  let param = {
    autoStart: checked
  }
  await startOrStopAllAsync({ param });
}

</script>

<style scoped></style>
