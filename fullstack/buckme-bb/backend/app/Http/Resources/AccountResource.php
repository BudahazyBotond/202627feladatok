<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class AccountResource extends JsonResource
{
    /**
     * Transform the resource into an array.
     *
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            "id" => $this->id,
            "type" => $this->type,
            "name" => $this->name,
            "balance" => $this->balance,
            "client_id" => $this->client_id,
            "client" => new ClientResource($this->whenLoaded("client")),
            "sent_transactions" => TransactionResource::collection($this->whenLoaded("sentTransactions")),
            "received_transactions" => TransactionResource::collection($this->whenLoaded("recivedTransactions")),

        ];
    }
}
