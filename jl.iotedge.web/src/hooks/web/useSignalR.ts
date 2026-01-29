import * as signalR from '@microsoft/signalr';
import { useUserStoreWithOut } from '/@/store/modules/user';
import { useGlobSetting } from '/@/hooks/setting';
const { wsUrl } = useGlobSetting();

let connection: signalR.HubConnection;
export function useSignalR() {
  /**
   * 开始连接SignalR
   */
  async function startConnect() {
    try {
      connectionsignalR();
      await connection.start();
    } catch (err) {
      console.log(err);
      setTimeout(() => startConnect(), 5000);
    }
  }

  /**
   * 关闭SignalR连接
   */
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


    //测试消息
    connection.on('ReceiveTestMsgAsync', ReceiveTestMsgHandlerAsync);
    connection.on('ReceiveDeviceVariableChangeAsync', receiveDeviceVariableChangeHandler);
  }
 
  function ReceiveTestMsgHandlerAsync(messge :any){
    console.log("和解:",messge);
  }
 
  function receiveDeviceVariableChangeHandler(messge :any){
    console.log("DataChange:",messge);
    return messge;
  }
 
  return { startConnect, closeConnect,receiveDeviceVariableChangeHandler };
}
