import {UserManager} from 'oidc-client-ts';
import {environment} from '../../environments/environment';
const manager = new UserManager({...environment, response_type:'code', redirect_uri:location.origin+'/', automaticSilentRenew:false});
export async function token(){
  const params = new URLSearchParams(location.search);
  if(params.has('code') || params.has('error')){
    try { await manager.signinRedirectCallback(); }
    finally { history.replaceState({},'', '/'); }
  }
  const user = await manager.getUser();
  if(!user || user.expired){
    await manager.signinRedirect();
    throw Error('در حال ورود');
  }
  return user.access_token;
}
