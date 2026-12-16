/* eslint-disable */
/* tslint:disable */
// @ts-nocheck
/*
 * ---------------------------------------------------------------
 * ## THIS FILE WAS GENERATED VIA SWAGGER-TYPESCRIPT-API        ##
 * ##                                                           ##
 * ## AUTHOR: acacode                                           ##
 * ## SOURCE: https://github.com/acacode/swagger-typescript-api ##
 * ---------------------------------------------------------------
 */

export interface HolidayRequestDto {
  username?: string;
  /** @format double */
  hours?: number;
  /** @format guid */
  holidayRequestId?: string;
  /** @format guid */
  userId?: string;
  /** @format date-time */
  startDate?: string;
  /** @format date-time */
  endDate?: string;
  account?: string;
  status?: string;
  comment?: string | null;
  /** @format guid */
  decidedBy?: string | null;
  decisionReason?: string | null;
  /** @format date-time */
  createdAt?: string;
}

export interface CreateHolidayRequestDto {
  /** @format date-time */
  startDate: string;
  /** @format date-time */
  endDate: string;
  /** @minLength 1 */
  account: string;
  /** @maxLength 500 */
  comment?: string | null;
}

export interface RejectHolidayRequestDto {
  /**
   * @minLength 3
   * @maxLength 500
   */
  reason: string;
}

export interface PayoutDto {
  /** @format guid */
  payoutId?: string;
  /** @format guid */
  userId?: string;
  account?: string;
  /** @format date-time */
  periodEarnedFrom?: string;
  /** @format double */
  hours?: number;
  reason?: string;
  /** @format guid */
  registeredBy?: string;
  /** @format date-time */
  createdAt?: string;
}

export interface CreatePayoutDto {
  /**
   * @format guid
   * @minLength 1
   */
  userId: string;
  /** @minLength 1 */
  account: string;
  /** @format date-time */
  periodEarnedFrom: string;
  /**
   * @format double
   * @min 0.01
   * @max 1000
   */
  hours?: number;
  /** @minLength 1 */
  reason: string;
}

export interface EmployerCancelHolidayRequestDto {
  /**
   * @minLength 3
   * @maxLength 500
   */
  reason: string;
}

export interface BalanceDto {
  /** @format guid */
  userId?: string;
  username?: string;
  /** @format double */
  weeks1To5RemainingHours?: number;
  /** @format double */
  week6RemainingHours?: number;
  periods?: HolidayPeriodDto[];
}

export interface HolidayPeriodDto {
  account?: string;
  /** @format date-time */
  earnedFrom?: string;
  /** @format date-time */
  earnedTo?: string;
  /** @format date-time */
  usableFrom?: string;
  /** @format date-time */
  usableTo?: string;
  /** @format double */
  earnedHours?: number;
  /** @format double */
  usedHours?: number;
  /** @format double */
  paidOutHours?: number;
  /** @format double */
  remainingHours?: number;
}

export interface RuleParameterDto {
  /** @format guid */
  ruleParameterId?: string;
  key?: string;
  /** @format double */
  value?: number;
  /** @format date-time */
  effectiveFrom?: string;
  /** @format date-time */
  createdAt?: string;
}

export interface CreateRuleParameterDto {
  /** @minLength 1 */
  key: string;
  /**
   * @format double
   * @min 0
   * @max 100
   */
  value?: number;
  /** @format date-time */
  effectiveFrom: string;
}

export interface LoginResponseDto {
  /** @format guid */
  userId?: string;
  username?: string;
  role?: string;
  token?: string;
}

export interface LoginRequestDto {
  /** @minLength 1 */
  username: string;
  /** @minLength 1 */
  password: string;
}

export interface UserDto {
  /** @format guid */
  userId?: string;
  username?: string;
  role?: string;
  /** @format date-time */
  employmentStart?: string;
  /** @format date-time */
  employmentEnd?: string | null;
  /** @format double */
  mondayHours?: number;
  /** @format double */
  tuesdayHours?: number;
  /** @format double */
  wednesdayHours?: number;
  /** @format double */
  thursdayHours?: number;
  /** @format double */
  fridayHours?: number;
}

export interface CreateUserRequestDto {
  /**
   * @minLength 3
   * @maxLength 50
   */
  username: string;
  /**
   * @minLength 8
   * @maxLength 128
   */
  password: string;
  /** @minLength 1 */
  role: string;
  /** @format date-time */
  employmentStart: string;
  /**
   * @format double
   * @min 0
   * @max 24
   */
  mondayHours?: number;
  /**
   * @format double
   * @min 0
   * @max 24
   */
  tuesdayHours?: number;
  /**
   * @format double
   * @min 0
   * @max 24
   */
  wednesdayHours?: number;
  /**
   * @format double
   * @min 0
   * @max 24
   */
  thursdayHours?: number;
  /**
   * @format double
   * @min 0
   * @max 24
   */
  fridayHours?: number;
}

export type QueryParamsType = Record<string | number, any>;
export type ResponseFormat = keyof Omit<Body, "body" | "bodyUsed">;

export interface FullRequestParams extends Omit<RequestInit, "body"> {
  /** set parameter to `true` for call `securityWorker` for this request */
  secure?: boolean;
  /** request path */
  path: string;
  /** content type of request body */
  type?: ContentType;
  /** query params */
  query?: QueryParamsType;
  /** format of response (i.e. response.json() -> format: "json") */
  format?: ResponseFormat;
  /** request body */
  body?: unknown;
  /** base url */
  baseUrl?: string;
  /** request cancellation token */
  cancelToken?: CancelToken;
}

export type RequestParams = Omit<
  FullRequestParams,
  "body" | "method" | "query" | "path"
>;

export interface ApiConfig<SecurityDataType = unknown> {
  baseUrl?: string;
  baseApiParams?: Omit<RequestParams, "baseUrl" | "cancelToken" | "signal">;
  securityWorker?: (
    securityData: SecurityDataType | null,
  ) => Promise<RequestParams | void> | RequestParams | void;
  customFetch?: typeof fetch;
}

export interface HttpResponse<D extends unknown, E extends unknown = unknown>
  extends Response {
  data: D;
  error: E;
}

type CancelToken = Symbol | string | number;

export enum ContentType {
  Json = "application/json",
  JsonApi = "application/vnd.api+json",
  FormData = "multipart/form-data",
  UrlEncoded = "application/x-www-form-urlencoded",
  Text = "text/plain",
}

export class HttpClient<SecurityDataType = unknown> {
  public baseUrl: string =
    "https://business-esbjerg-holiday-api-examproj.fly.dev";
  private securityData: SecurityDataType | null = null;
  private securityWorker?: ApiConfig<SecurityDataType>["securityWorker"];
  private abortControllers = new Map<CancelToken, AbortController>();
  private customFetch = (...fetchParams: Parameters<typeof fetch>) =>
    fetch(...fetchParams);

  private baseApiParams: RequestParams = {
    credentials: "same-origin",
    headers: {},
    redirect: "follow",
    referrerPolicy: "no-referrer",
  };

  constructor(apiConfig: ApiConfig<SecurityDataType> = {}) {
    Object.assign(this, apiConfig);
  }

  public setSecurityData = (data: SecurityDataType | null) => {
    this.securityData = data;
  };

  protected encodeQueryParam(key: string, value: any) {
    const encodedKey = encodeURIComponent(key);
    return `${encodedKey}=${encodeURIComponent(typeof value === "number" ? value : `${value}`)}`;
  }

  protected addQueryParam(query: QueryParamsType, key: string) {
    return this.encodeQueryParam(key, query[key]);
  }

  protected addArrayQueryParam(query: QueryParamsType, key: string) {
    const value = query[key];
    return value.map((v: any) => this.encodeQueryParam(key, v)).join("&");
  }

  protected toQueryString(rawQuery?: QueryParamsType): string {
    const query = rawQuery || {};
    const keys = Object.keys(query).filter(
      (key) => "undefined" !== typeof query[key],
    );
    return keys
      .map((key) =>
        Array.isArray(query[key])
          ? this.addArrayQueryParam(query, key)
          : this.addQueryParam(query, key),
      )
      .join("&");
  }

  protected addQueryParams(rawQuery?: QueryParamsType): string {
    const queryString = this.toQueryString(rawQuery);
    return queryString ? `?${queryString}` : "";
  }

  private contentFormatters: Record<ContentType, (input: any) => any> = {
    [ContentType.Json]: (input: any) =>
      input !== null && (typeof input === "object" || typeof input === "string")
        ? JSON.stringify(input)
        : input,
    [ContentType.JsonApi]: (input: any) =>
      input !== null && (typeof input === "object" || typeof input === "string")
        ? JSON.stringify(input)
        : input,
    [ContentType.Text]: (input: any) =>
      input !== null && typeof input !== "string"
        ? JSON.stringify(input)
        : input,
    [ContentType.FormData]: (input: any) => {
      if (input instanceof FormData) {
        return input;
      }

      return Object.keys(input || {}).reduce((formData, key) => {
        const property = input[key];
        formData.append(
          key,
          property instanceof Blob
            ? property
            : typeof property === "object" && property !== null
              ? JSON.stringify(property)
              : `${property}`,
        );
        return formData;
      }, new FormData());
    },
    [ContentType.UrlEncoded]: (input: any) => this.toQueryString(input),
  };

  protected mergeRequestParams(
    params1: RequestParams,
    params2?: RequestParams,
  ): RequestParams {
    return {
      ...this.baseApiParams,
      ...params1,
      ...(params2 || {}),
      headers: {
        ...(this.baseApiParams.headers || {}),
        ...(params1.headers || {}),
        ...((params2 && params2.headers) || {}),
      },
    };
  }

  protected createAbortSignal = (
    cancelToken: CancelToken,
  ): AbortSignal | undefined => {
    if (this.abortControllers.has(cancelToken)) {
      const abortController = this.abortControllers.get(cancelToken);
      if (abortController) {
        return abortController.signal;
      }
      return void 0;
    }

    const abortController = new AbortController();
    this.abortControllers.set(cancelToken, abortController);
    return abortController.signal;
  };

  public abortRequest = (cancelToken: CancelToken) => {
    const abortController = this.abortControllers.get(cancelToken);

    if (abortController) {
      abortController.abort();
      this.abortControllers.delete(cancelToken);
    }
  };

  public request = async <T = any, E = any>({
    body,
    secure,
    path,
    type,
    query,
    format,
    baseUrl,
    cancelToken,
    ...params
  }: FullRequestParams): Promise<HttpResponse<T, E>> => {
    const secureParams =
      ((typeof secure === "boolean" ? secure : this.baseApiParams.secure) &&
        this.securityWorker &&
        (await this.securityWorker(this.securityData))) ||
      {};
    const requestParams = this.mergeRequestParams(params, secureParams);
    const queryString = query && this.toQueryString(query);
    const payloadFormatter = this.contentFormatters[type || ContentType.Json];
    const responseFormat = format || requestParams.format;

    return this.customFetch(
      `${baseUrl || this.baseUrl || ""}${path}${queryString ? `?${queryString}` : ""}`,
      {
        ...requestParams,
        headers: {
          ...(requestParams.headers || {}),
          ...(type && type !== ContentType.FormData
            ? { "Content-Type": type }
            : {}),
        },
        signal:
          (cancelToken
            ? this.createAbortSignal(cancelToken)
            : requestParams.signal) || null,
        body:
          typeof body === "undefined" || body === null
            ? null
            : payloadFormatter(body),
      },
    ).then(async (response) => {
      const r = response as HttpResponse<T, E>;
      r.data = null as unknown as T;
      r.error = null as unknown as E;

      const responseToParse = responseFormat ? response.clone() : response;
      const data = !responseFormat
        ? r
        : await responseToParse[responseFormat]()
            .then((data) => {
              if (r.ok) {
                r.data = data;
              } else {
                r.error = data;
              }
              return r;
            })
            .catch((e) => {
              r.error = e;
              return r;
            });

      if (cancelToken) {
        this.abortControllers.delete(cancelToken);
      }

      if (!response.ok) throw data;
      return data;
    });
  };
}

/**
 * @title My Title
 * @version 1.0.0
 * @baseUrl https://business-esbjerg-holiday-api-examproj.fly.dev
 */
export class Api<
  SecurityDataType extends unknown,
> extends HttpClient<SecurityDataType> {
  holiday = {
    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayCreateRequest
     * @request POST:/Holiday/CreateRequest
     * @secure
     */
    holidayCreateRequest: (
      data: CreateHolidayRequestDto,
      params: RequestParams = {},
    ) =>
      this.request<HolidayRequestDto, any>({
        path: `/Holiday/CreateRequest`,
        method: "POST",
        body: data,
        secure: true,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayCancelRequest
     * @request POST:/Holiday/CancelRequest/{id}
     * @secure
     */
    holidayCancelRequest: (id: string, params: RequestParams = {}) =>
      this.request<HolidayRequestDto, any>({
        path: `/Holiday/CancelRequest/${id}`,
        method: "POST",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayApproveRequest
     * @request POST:/Holiday/ApproveRequest/{id}
     * @secure
     */
    holidayApproveRequest: (id: string, params: RequestParams = {}) =>
      this.request<HolidayRequestDto, any>({
        path: `/Holiday/ApproveRequest/${id}`,
        method: "POST",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayRejectRequest
     * @request POST:/Holiday/RejectRequest/{id}
     * @secure
     */
    holidayRejectRequest: (
      id: string,
      data: RejectHolidayRequestDto,
      params: RequestParams = {},
    ) =>
      this.request<HolidayRequestDto, any>({
        path: `/Holiday/RejectRequest/${id}`,
        method: "POST",
        body: data,
        secure: true,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayRegisterPayout
     * @request POST:/Holiday/RegisterPayout
     * @secure
     */
    holidayRegisterPayout: (
      data: CreatePayoutDto,
      params: RequestParams = {},
    ) =>
      this.request<PayoutDto, any>({
        path: `/Holiday/RegisterPayout`,
        method: "POST",
        body: data,
        secure: true,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayEmployerCancelRequest
     * @request POST:/Holiday/EmployerCancelRequest/{id}
     * @secure
     */
    holidayEmployerCancelRequest: (
      id: string,
      data: EmployerCancelHolidayRequestDto,
      params: RequestParams = {},
    ) =>
      this.request<HolidayRequestDto, any>({
        path: `/Holiday/EmployerCancelRequest/${id}`,
        method: "POST",
        body: data,
        secure: true,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayGetMyRequests
     * @request GET:/Holiday/GetMyRequests
     * @secure
     */
    holidayGetMyRequests: (params: RequestParams = {}) =>
      this.request<HolidayRequestDto[], any>({
        path: `/Holiday/GetMyRequests`,
        method: "GET",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayGetMyBalance
     * @request GET:/Holiday/GetMyBalance
     * @secure
     */
    holidayGetMyBalance: (params: RequestParams = {}) =>
      this.request<BalanceDto, any>({
        path: `/Holiday/GetMyBalance`,
        method: "GET",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayGetRequests
     * @request GET:/Holiday/GetRequests
     * @secure
     */
    holidayGetRequests: (
      query?: {
        status?: string | null;
      },
      params: RequestParams = {},
    ) =>
      this.request<HolidayRequestDto[], any>({
        path: `/Holiday/GetRequests`,
        method: "GET",
        query: query,
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayGetPayouts
     * @request GET:/Holiday/GetPayouts
     * @secure
     */
    holidayGetPayouts: (params: RequestParams = {}) =>
      this.request<PayoutDto[], any>({
        path: `/Holiday/GetPayouts`,
        method: "GET",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayGetAllBalances
     * @request GET:/Holiday/GetAllBalances
     * @secure
     */
    holidayGetAllBalances: (params: RequestParams = {}) =>
      this.request<BalanceDto[], any>({
        path: `/Holiday/GetAllBalances`,
        method: "GET",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Holiday
     * @name HolidayGetBalance
     * @request GET:/Holiday/GetBalance/{userId}
     * @secure
     */
    holidayGetBalance: (userId: string, params: RequestParams = {}) =>
      this.request<BalanceDto, any>({
        path: `/Holiday/GetBalance/${userId}`,
        method: "GET",
        secure: true,
        format: "json",
        ...params,
      }),
  };
  rule = {
    /**
     * No description
     *
     * @tags Rule
     * @name RuleGetParameters
     * @request GET:/Rule/GetParameters
     * @secure
     */
    ruleGetParameters: (params: RequestParams = {}) =>
      this.request<RuleParameterDto[], any>({
        path: `/Rule/GetParameters`,
        method: "GET",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags Rule
     * @name RuleAddParameter
     * @request POST:/Rule/AddParameter
     * @secure
     */
    ruleAddParameter: (
      data: CreateRuleParameterDto,
      params: RequestParams = {},
    ) =>
      this.request<RuleParameterDto, any>({
        path: `/Rule/AddParameter`,
        method: "POST",
        body: data,
        secure: true,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),
  };
  user = {
    /**
     * No description
     *
     * @tags User
     * @name UserLogin
     * @request POST:/User/Login
     */
    userLogin: (data: LoginRequestDto, params: RequestParams = {}) =>
      this.request<LoginResponseDto, any>({
        path: `/User/Login`,
        method: "POST",
        body: data,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags User
     * @name UserCreateUser
     * @request POST:/User/CreateUser
     * @secure
     */
    userCreateUser: (data: CreateUserRequestDto, params: RequestParams = {}) =>
      this.request<UserDto, any>({
        path: `/User/CreateUser`,
        method: "POST",
        body: data,
        secure: true,
        type: ContentType.Json,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags User
     * @name UserGetUsers
     * @request GET:/User/GetUsers
     * @secure
     */
    userGetUsers: (params: RequestParams = {}) =>
      this.request<UserDto[], any>({
        path: `/User/GetUsers`,
        method: "GET",
        secure: true,
        format: "json",
        ...params,
      }),

    /**
     * No description
     *
     * @tags User
     * @name UserSetEmploymentEnd
     * @request POST:/User/SetEmploymentEnd/{userId}
     * @secure
     */
    userSetEmploymentEnd: (
      userId: string,
      query?: {
        /** @format date-time */
        employmentEnd?: string;
      },
      params: RequestParams = {},
    ) =>
      this.request<UserDto, any>({
        path: `/User/SetEmploymentEnd/${userId}`,
        method: "POST",
        query: query,
        secure: true,
        format: "json",
        ...params,
      }),
  };
}
