const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/$/, '');

export interface ApiClientResponse<TData> {
  data: TData;
  status: number;
  headers: Headers;
}

export const customFetch = async <TResponse>(
  url: string,
  options?: RequestInit,
): Promise<TResponse> => {
  const targetUrl = url.startsWith('http') ? url : `${API_BASE_URL}${url}`;

  const response = await fetch(targetUrl, {
    ...options,
    headers: {
      Accept: 'application/json',
      ...options?.headers,
    },
  });

  const contentType = response.headers.get('content-type') ?? '';
  const data = contentType.includes('application/json')
    ? await response.json()
    : await response.text();

  return {
    data,
    status: response.status,
    headers: response.headers,
  } as TResponse;
};
