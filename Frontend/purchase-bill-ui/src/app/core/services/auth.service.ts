import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { LoginRequest } from '../../shared/models/login.model';


@Injectable({
providedIn:'root'
})


export class AuthService {


constructor(
private api:ApiService
){}



login(data:LoginRequest)
{

return this.api.post(
'auth/login',
data
);

}




saveToken(token:string)
{

localStorage.setItem(
'token',
token
);

}



getToken()
{

return localStorage.getItem(
'token'
);

}



logout()
{

localStorage.clear();

}



isLoggedIn()
{

return !!this.getToken();

}


}